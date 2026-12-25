# 04 — State Management (Redux)

## Store Configuration (`src/redux/store.js`)

```js
export const store = configureStore({
  reducer: {
    users: usersReducer,
    events: eventsReducer,
    auth: authReducer,
    cmeRegistration: cmeRegistrationReducer,
    organizer: organizerReducer,
  },
  devTools: {
    actionSanitizer: (action) => /* redacts password in auth/login/pending action logs */,
  },
});

setupInterceptors(store); // wires axios interceptors to read store.getState().auth.token
```

Five slices total: `auth`, `events`, `users`, `cmeRegistration`, `organizer`.

---

## `auth` slice (`redux/auth/authSlice.js`)

**State:**
```js
{ user: null | object, token: null | string, status: "idle"|"loading"|"succeeded"|"failed", error: null|string }
```

**Initialization:** On slice load, reads `localStorage` via `helpers.js` (`getStoredToken`, `isTokenValid`, `getStoredUser`) to hydrate `user`/`token` on page refresh. Note: `isTokenValid` currently always returns `true` (JWT expiry check is commented out — a TODO/known gap).

**Thunks:**
- `login({ email, password })` → calls `authService.loginApi` → `POST /api/Auth/user/login` → on success stores `user`/`token` in both Redux state and `localStorage`.
- `register(formData)` → calls `authService.registerApi` → `POST /user/signup` → on success shows a toast ("Signup successful") but does **not** auto-login (user must log in separately). On failure shows an error toast.

**Reducers:**
- `logout()` — clears `user`/`token` from state and `localStorage`.

**Consumers:** `ProtectedRoute`, `NavBar`, `App.jsx` (logout handler), `AuthModal`, `AddCme` (organizer email), `MyCme`/`Registrations`/`Payments` (organizer email/cmeIds), `UserProfile`, `PaymentHistory`.

---

## `events` slice (`redux/events/eventsSlice.js`)

**State:**
```js
{ events: [], stats: { totalEvents: 0, registered: 0, upcoming: 0 }, loading: false, error: null }
```

**Thunks:**
- `getUpcomingEvents(startDateFrom)` → `services/eventsApi.fetchUpcomingEvents` → `GET /api/CME/cme?startDateFrom=...` (falls back to hardcoded `sampleEvents` on error).
- `getEventStats()` → `services/eventsApi.fetchEventStats` → `GET /events/stats` (falls back to a hardcoded stats object on error).

**Dispatched from:** `App.jsx` (on mount, with `now = new Date().toISOString()`), also referenced in `Home.jsx` imports (though the actual dispatch happens once at the App level).

**Consumers:** `Home.jsx` (event grid, filters, stats), `PaymentHistory.jsx` (to enrich payment rows with event title/credits via `eventMap`).

---

## `cmeRegistration` slice (`redux/events/cmeRegistrationSlice.js`)

**State:**
```js
{ submitting: false, successMessage: null, errorMessage: null, errors: null }
```

**Thunk:**
- `submitCMERegistration(payload)` → `services/cmeRegistrationApi.registerCME` → `POST /api/CMERegistration/registerCME`. On success/failure, shows toast notifications (`id: "cmeRegister"` prevents duplicate toasts).

**Reducer:**
- `clearCMERegistrationStatus()` — resets success/error messages (called when the registration modal is closed).

**Consumers:** `PaymentForm.jsx` (dispatches the thunk), `Home.jsx` (clears status on modal close).

---

## `organizer` slice (`redux/organizer/OrganizerSlice.js`)

**State:**
```js
{ selectedCme: null /* { cmeId, title } */, cmeIds: [] /* organizer's CME IDs */ }
```

**Reducers (synchronous only — no thunks):**
- `setListCmes(cmeIds)` — called by `MyCme.jsx` after fetching the organizer's CMEs.
- `setSelectedCmeRegistrations(cme)` / `clearSelectedCmeRegistrations()` — defined but not obviously wired up in the reviewed components (may be used for future features or dead code).

**Consumers:** `MyCme.jsx` (writer), `Registrations.jsx` & `Payments.jsx` (readers — build the CME-selector chip UI from `cmeIds`).

---

## `users` slice (`redux/users/usersSlice.js`)

**State:**
```js
{ users: [], loading: false, error: null }
```

**Thunk:**
- `getUsers()` → `services/usersApi.fetchAllUsers` → `GET /User/GetAllUsers` on a **separate, unauthenticated** axios instance (baseURL `.../apii`). Falls back to hardcoded `sampleUsers` on error.

**Consumers:** `Doctors.jsx` (doctor directory grid).

---

## Cross-cutting Concerns

- **Toasts as side effects in reducers**: Several `extraReducers` call `toast.success`/`toast.error` directly inside the reducer case (e.g., `register.fulfilled`, `submitCMERegistration.fulfilled/rejected`). This is a slight anti-pattern (reducers should be pure) but works in practice since `react-hot-toast` doesn't rely on React context/store.
- **No `RTK Query`**: Despite using Redux Toolkit, the project manually writes `createAsyncThunk` + axios calls rather than using `createApi`. Consider this if refactoring is on the roadmap.
- **Inconsistent data fetching**: Organizer components (`MyCme`, `Registrations`, `Payments`, `PaymentHistory`) fetch data directly with `axiosInstance` inside `useEffect`, bypassing Redux entirely (local `useState` only). Only `cmeIds`/`selectedCme` in `OrganizerSlice` are shared via Redux.

