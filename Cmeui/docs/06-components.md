# 06 — Component Catalog

## `components/` (root-level)

| Component | Purpose |
|---|---|
| `NavBar.jsx` | Sticky top nav. Shows logo, nav links (Home, Organizer — role-filtered), notification bell (if logged in), Login button or profile dropdown (My Profile, Settings, Logout). |
| `AuthModal.jsx` | Combined Login/Register modal. Toggles `isLogin` state; validates fields; dispatches `login`/`register` thunks; supports `onSuccess` callback (used by `Home.jsx` to resume a pending registration). |
| `DoctorCard.jsx` | Compact doctor summary card (image, rating, experience, location, fee, "View Profile" button) for the `/doctors` grid. |
| `DoctorProfile.jsx` | Full doctor profile detail view (contact info, availability, fee, about, experience/education/certification, specializations, mock reviews). Uses static text from `constants/doctorProfile.constants.js`. |
| `ImageWithFallback.jsx` | `<img>` wrapper that swaps to an inline base64 SVG placeholder on load error. |

## `components/constants/`

| File | Purpose |
|---|---|
| `doctorProfile.constants.js` | Static labels/text for `DoctorCard`/`DoctorProfile` (section titles, mock reviewers, specialization tags, etc.) |
| `eventDetailsText.js` | Static labels/text for `EventDetails.jsx` (`EVENT_DETAIL_TEXTS`) |

## `components/events/` — Event Discovery & Registration

| Component | Purpose |
|---|---|
| `EventCard.jsx` | Grid card for an event: image, category badge, credit badge, seat-status badges (Full/Almost Full/Limited), title/description, date/time/location meta, featured speaker avatar, fee display, CTA button. Wrapped in `React.memo`. |
| `EventCarousel.jsx` | Swiper-based carousel (likely for featured/hero events — verify usage before removing). |
| `EventDetails.jsx` | Full event detail page: hero image w/ gradient overlay, registration fee card + Register CTA, event details grid, seat availability, schedule, speakers, organizer contact info, location, additional info. |
| `EventFilters.jsx` | Filter bar: date picker, city dropdown (`CityDropDown`), speciality quick-buttons, price/credits range sliders, active-filter chips (with overflow via `MoreFiltersPopOver`), "Clear all". |
| `EventRegistrationModal.jsx` | Modal shown when a user clicks Register: shows `RegistrationFees`, `PaymentDetails` (organizer's bank/UPI info), and `PaymentForm` (user submits their own payment proof). |
| `PaymentForm.jsx` | Form for the user to submit payment proof (amount, date, transaction ID, mode, message) → dispatches `submitCMERegistration`. |
| `PaymentDetails.jsx` | Displays the organizer's bank account details (for the user to send payment to). |
| `RegistrationFees.jsx` | Displays the fee tiers for the event being registered for. |
| `AdditionalInfo.jsx` | Renders `event.additionalInformation` list (bullet notes like "Lunch included"). |
| `CmeCreditBadge.jsx` | Small badge showing CME credit points. |
| `EventCTAButton.jsx` | The register/view button on `EventCard`, label-driven (`ctaLabel` prop). |
| `EventImage.jsx` | Wraps `ImageWithFallback` with event-card-specific sizing/styles. |
| `EventLocationCard.jsx` | Card showing venue address (possibly with a map placeholder). |
| `ScheduleItem.jsx` | Single schedule/session row (date, time, topic) used in `EventDetails`. |
| `SeatAvailabilityCard.jsx` | Visual seat-capacity indicator (total vs. registered). |
| `StatsCard.jsx` | Generic icon+label+value stat tile used on the `Home.jsx` stats strip. |

## `components/orginizer/` — Organizer Dashboard *(folder name has a typo: "orginizer")*

| Component | Purpose |
|---|---|
| `AddCme.jsx` | Large multi-step (10-step) wizard for creating/editing a CME event. Steps: Basic Info → Date & Location → Capacity & Credits → Fees → Schedule → Speakers → Organizer & Contact → Payment (conditional on paid event) → Additional Info → Review. Handles client-side validation per step and maps backend field-validation errors (`err.response.data.errors`) back onto form fields. Supports `mode="add"` (create) and `mode="edit"` (pre-filled via `initialData`). |
| `MyCme.jsx` | Organizer's CME list (ag-grid). Fetches CMEs by `organizerEmail`, supports search (`quickFilterText`), inline Edit (opens `EditCmeModal`) and Delete (with confirmation dialog). Dispatches `setListCmes` to populate `organizer.cmeIds` for use by `Registrations`/`Payments`. |
| `EditCmeModal.jsx` | Thin modal wrapper around `AddCme` with `mode="edit"`. |
| `Registrations.jsx` | Attendance management: CME-selector chips (from `organizer.cmeIds`), ag-grid of registrants with a "Mark Present/Undo" action (optimistic update + rollback on failure), search, and a Present/Total counter. |
| `Payments.jsx` | Payment verification: CME-selector chips, ag-grid of flattened payment records (amount, mode, status), action buttons to set status to Confirmed/Rejected/Reversal (optimistic update + rollback), search, and a "Revenue (Confirmed)" summary tile. |
| `ChipSelector.jsx` | Reusable multi-select "chips" input with type-ahead filtering (used for specialities/categories in `AddCme`). |
| `TimePicker.jsx` | Custom 12-hour time picker (hour/minute/AM-PM selects) that emits a formatted `"HH:MM AM/PM"` string. |

## `components/ui/` — Reusable Primitives

| Component | Purpose |
|---|---|
| `Avatar.jsx` | Generic avatar (likely initials-based) used for speaker/user representations. |
| `Badge.jsx` | Generic pill/badge component. |
| `Card.jsx` | Generic card container. |
| `CityDropDown.jsx` | City selector dropdown used in `EventFilters`. |
| `CmeLogo.jsx` | App logo mark, used in `NavBar`. |
| `FilterSelect.jsx` | Generic labeled `<select>` for filter UIs. |
| `GridDateEditor.jsx` / `GridNumberEditor.jsx` | Custom ag-grid cell editors for date/number fields (likely for editable grids, though current grids reviewed appear read-mostly with action buttons). |
| `IconLabel.jsx` | Icon + text label pairing helper. |
| `InfoRow.jsx` | Label/value row with optional link (`isLink`, `href`) — used in `EventDetails` organizer contact block. |
| `Meta.jsx` | Icon + text meta info snippet (used in `EventCard` for date/time/location). |
| `MoreFiltersPopOver.jsx` | Popover showing overflow filter chips beyond `EventFilters`'s `MAX_VISIBLE`. |
| `SeatStatbox.jsx` | Seat stat display box (likely feeding into `SeatAvailabilityCard`). |
| `SectionCard.jsx` | Titled card/section wrapper used throughout `EventDetails`. |
| `SpeakerCard.jsx` | Speaker bio card used in `EventDetails`. |

## `components/users/` — User Profile & Payments

| Component | Purpose |
|---|---|
| `UserProfile.jsx` | Tabbed page: "Profile" (renders `UserInfoCard`) and "Payment History" (renders `PaymentHistory`). |
| `UserInfoCard.jsx` | Displays the logged-in user's profile details. |
| `PaymentHistory.jsx` | Ag-grid of the user's own CME registrations/payments, enriched with event title/credits (via `state.events.events`), with summary metric cards (Registered CMEs, Accumulated Credits, Total Investment). |

## `components/utils/dataFormatter.js` — Shared Formatting Helpers

| Function | Purpose |
|---|---|
| `dateFormatter(isoDate)` | Formats ISO date → `"Mon DD, YYYY"` |
| `formatTimeRange(start, end)` / `formatHHMM(time)` | Formats `"HH:MM AM/PM"` time strings and ranges |
| `formatAddress(location)` | Joins `address, city` |
| `getFeeByCategory(fees, category)` | Finds a fee entry by category (currently unused in favor of `getFinalFeeInfo`, which just uses `fees[0]`) |
| `getFinalFeeInfo(fees, category)` | Computes `{ finalFee, hasDiscount }` from the **first** fee entry (note: `category` param is currently unused — bug/simplification to be aware of) |
| `getSeatStatus(totalSeats, registeredSeats, threshold=10)` | Computes `{ spotsLeft, isFull, isAlmostFull, isLimitedSeats }` |
| `getKeySpeakerLabel(speakers)` | Human-readable label of key speaker(s) |
| `getUniqueKeySpeakersFromSchedule(speakers)` | De-dupes key speakers by name (misnomer: operates on `speakers`, not `schedule`) |
| `getDiscountedFee({ price, discountPercent })` | Applies discount % to a single fee object |
| `toDateTimestamp(date)` | `Date.getTime()` helper for comparisons |
| `currencyFormatter` | `Intl.NumberFormat` for INR currency (used in `PaymentHistory`) |

