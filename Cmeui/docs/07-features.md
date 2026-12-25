# 07 — Feature Deep Dives

## 1. Authentication Flow

1. Unauthenticated user clicks **Login** (`NavBar`) or **Register/View & Register** on an event (`Home.jsx`/`EventCard`).
2. `AuthModal` opens (`isOpen=true`). Defaults to Login mode (`isLogin` toggled to `true` whenever the modal is closed/reopened via the `useEffect` reset).
3. User can toggle Login ⇄ Register. Register form includes: salutation, name, phone, user type (`doctor`/`organizer`), organization name (if organizer), email, password.
4. On submit:
   - **Login**: `dispatch(login({ email, password }))` → `authService.loginApi` → on success stores `token`/`user` in Redux + `localStorage`, closes modal (and calls `onSuccess` if provided, e.g., to resume event registration).
   - **Register**: `dispatch(register(formData))` → `authService.registerApi` → on success shows toast, flips modal to Login mode (does not auto-authenticate).
5. On 401 responses anywhere in the app (from the interceptor), the user is force-logged-out.
6. Token persistence: on app load, `authSlice`'s initial state reads `localStorage` (`getStoredToken`/`getStoredUser`) so refreshing the page keeps the user logged in. **Note**: JWT expiry is not actually validated (`isTokenValid` is a stub returning `true`).

### Two independent `AuthModal` instances
Both `App.jsx` and `Home.jsx` render their own `<AuthModal>` with separate `isAuthModalOpen` state. `App.jsx`'s modal is triggered by the Navbar's Login button; `Home.jsx`'s modal is triggered by the "guarded registration" flow (clicking Register while logged out). They don't share state — a minor duplication to be aware of if consolidating auth UI.

---

## 2. Event Discovery & Registration (`Home.jsx` + `components/events/*`)

1. On app mount, `App.jsx` dispatches `getUpcomingEvents(now)` — populates `state.events.events`.
2. `Home.jsx` computes:
   - `filteredEvents` — client-side filtering by `filters` (location/date/speciality/price/credits), all computed via `useMemo`.
   - `statsData` — single-pass reduce over `events` computing total seats, unique key-speaker count, free-event count, total credits.
3. Renders a responsive grid of `EventCard`s. Clicking a card (`onViewEventDetails`) sets `selectedEvent`, rendering `EventDetails` instead of the grid.
4. From `EventDetails`, clicking **Register**:
   - If unauthenticated → opens `AuthModal`, remembers `pendingEvent`; upon successful auth, auto-opens the registration modal for that event.
   - If authenticated → opens `EventRegistrationModal` directly.
5. `EventRegistrationModal` shows the fee tiers (`RegistrationFees`), the organizer's payment/bank details (`PaymentDetails`), and a `PaymentForm` for the user to submit their own payment proof (amount, date, transaction ID, mode, optional message).
6. `PaymentForm` submit → `dispatch(submitCMERegistration(payload))` → `POST /api/CMERegistration/registerCME`. Success/failure surfaced via toast + inline message; on success shows a "Close" button instead of "Submit".
7. Closing the modal clears the registration status (`clearCMERegistrationStatus`).

### Fee/Discount Logic
- `getFinalFeeInfo(fees)` — currently always reads `fees[0]` (ignores the `category` param), computing a discounted price if `discountPercent > 0`.
- `getDiscountedFee(fee)` — same discount math, but per-fee-object (used when rendering *all* fee tiers in `EventDetails`, not just the first).

### Seat Status Badges
`getSeatStatus(totalSeats, registeredSeats, threshold=10)` drives three badge states on `EventCard`:
- `isFull` → "Full" (gray)
- `isAlmostFull` (≤10 spots left) → "Almost Full" (orange)
- `isLimitedSeats` (≤5 spots left) → "Limited Seats" (red) — note both `isAlmostFull` and `isLimitedSeats` can be true simultaneously; `EventCard`'s JSX renders them as separate conditional blocks (not mutually exclusive — verify visual stacking).

---

## 3. Organizer Dashboard (`/organizer/*`)

Guarded by `ProtectedRoute` (`ADMIN`/`ORGANIZER` roles only).

### 3.1 My CMEs (`MyCme.jsx`)
- Fetches `GET /api/CME/cme?organizerEmail=<email>` on mount (and whenever `reloadCmes` bumps).
- Renders an ag-grid with columns: Actions (Edit/Delete), Title, Specialities, Categories, Start/End Date, Credits, Total Seats, Registered, Status (Active/Inactive badge).
- Dispatches `setListCmes(cmeIds)` so `Registrations`/`Payments` can build their CME selector.
- Edit → opens `EditCmeModal` (wraps `AddCme` in `mode="edit"`).
- Delete → confirmation dialog → `DELETE /api/CME/admin/cme/{cmeId}/delete`, optimistically removes from grid, bumps `reloadCmes` to refetch.

### 3.2 Add/Edit CME (`AddCme.jsx`)
A 10-step wizard (`STEPS` array) with per-step validation (`runValidation(stepIdx)`):
1. Basic Info (title, cmeId, description, specialities, categories)
2. Date & Location (start/end date & time, venue address)
3. Capacity & Credits (total seats, CME credits)
4. Fees (dynamic list of fee tiers: category, price, rule, discount%)
5. Schedule (dynamic list of sessions: date, time, topics)
6. Speakers (dynamic list: name, speciality, designation, bio, key-speaker flag)
7. Organizer & Contact (org info + contact person)
8. Payment (bank details — **only required if any fee > 0**; shows a "Free Event Detected" message otherwise)
9. Additional Info (comma-separated tags)
10. Review (read-only summary before submit)

On submit: re-runs validation for *all* steps; if any fail, jumps back to the first failing step. Otherwise `POST /api/CME/admin/cme/add` (create) or `PUT /api/CME/admin/cme/{cmeId}/update` (edit), then navigates to `/organizer`. Server-side field errors (`err.response.data.errors`, a path→messages map) are mapped back onto the `errors` state via `pathToField` (strips JSON-path syntax like `$.` and `[0]` → `.0`).

### 3.3 Registrations (`Registrations.jsx`)
- CME selector: chip buttons built from `state.organizer.cmeIds`.
- On CME select: `GET /api/CMERegistration/GetCMERegistrationByUserByCME?cmeId=...`.
- Ag-grid: User ID, Email, Attendance Status badge, "Mark Present/Undo" button.
- Toggling attendance: optimistic UI update, then `PATCH /api/CMERegistration/UpdateCMERegistration` with `{ cmeId, emailId, isCMEAttended, transactionId: "0" }`; rolls back on failure.
- Shows a live "Present: X / Y" counter.

### 3.4 Payments (`Payments.jsx`)
- Same CME-selector pattern as Registrations.
- Fetches the same endpoint, then **flattens** `paymentDetails[0]` into top-level fields (`amount`, `paymentStatus`, `transactionId`, `modeOfPayment`) for grid display.
- Ag-grid: TXN ID, Participant, Amount (₹), Mode, Status badge, Verify actions (Confirm/Reject/Reversal via `CheckCircle`/`XCircle`/`RotateCcw` icon buttons).
- `updatePaymentStatus(row, newStatus)`: optimistic update, then `PATCH /api/CMERegistration/UpdateCMERegistration` with `{ cmeId, emailId, transactionId, status }`; rolls back on failure.
- Shows a "Revenue (Confirmed)" tile summing amounts where `paymentStatus === 'Confirmed'`.

---

## 4. Doctors Directory (`Doctors.jsx`)

- Dispatches `getUsers()` on mount → `GET /User/GetAllUsers` (unauthenticated, separate axios instance).
- Renders `DoctorCard` grid; clicking "View Profile" swaps to `DoctorProfile` (all client-side, no route change — `selectedDoctor` local state).
- `DoctorProfile` renders mostly static/mock content (reviews, education, certification) alongside real doctor fields (name, specialty, rating, experience, location, fee, availability).

---

## 5. User Profile & Payment History

- `UserProfile.jsx` — tab switcher between `UserInfoCard` (profile fields from `state.auth.user`) and `PaymentHistory` (own registration/payment records).
- `PaymentHistory.jsx`:
  - Fetches `GET /api/CMERegistration/GetCMERegistrationByUserByCME?emailId=<user.email>`.
  - Enriches each registration with event info (`title`, `credits`, `startDate`) by cross-referencing `state.events.events` (built into an `eventMap` keyed by `cmeId`).
  - Flattens multiple `paymentDetails` entries per registration into individual grid rows (or a placeholder "NO PAYMENT" row if none exist).
  - Shows summary metrics: Registered CMEs (unique `cmeId` count), Accumulated Credits, Total Investment (sum of all payment amounts), formatted via `currencyFormatter` (INR).

