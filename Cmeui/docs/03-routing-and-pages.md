# 03 — Routing & Pages

## Router Setup

`src/main.jsx` wraps the app in `<BrowserRouter>`. `src/App.jsx` defines all routes using `react-router-dom` v7's `<Routes>/<Route>`.

## Route Table

| Path | Component | Access | Notes |
|---|---|---|---|
| `/` | `Home` | Public | Event discovery/listing page |
| `/doctors` | `Doctors` | Public | Doctor directory |
| `/profile` | `UserProfile` | Public (renders user data if logged in) | Not wrapped in `ProtectedRoute` — relies on internal `user` check |
| `/organizer` | `OrganizerDashboard` (layout) | `ADMIN`, `ORGANIZER` (via `ProtectedRoute`) | Parent layout w/ sidebar + `<Outlet />` |
| `/organizer` (index) | `MyCme` | same as parent | Organizer's list of CMEs (ag-grid) |
| `/organizer/add` | `AddCME` | same as parent | Multi-step "Add CME" wizard |
| `/organizer/registrations` | `Registrations` | same as parent | Attendance management per CME |
| `/organizer/payments` | `Payments` | same as parent | Payment verification per CME |

## Route Guard: `ProtectedRoute.jsx`

```jsx
export default function ProtectedRoute({ allowedRoles, children }) {
  const { user, token } = useSelector((state) => state.auth);
  if (!token || !user) return <Navigate to="/" replace />;
  if (allowedRoles && !allowedRoles.includes(user.userRole)) return <Navigate to="/" replace />;
  return children;
}
```

- Redirects to `/` if not authenticated, or if the user's `userRole` isn't in `allowedRoles`.
- Only used for the `/organizer` route tree currently.

## App Shell (`App.jsx`)

- Renders `Navbar` (always visible) with `onLoginClick`/`onLogoutclick` handlers.
- Renders a single global `AuthModal` (state: `isAuthModalOpen`), separate from the one instantiated inside `Home.jsx` (see below — there are two independent `AuthModal` instances in the app).
- Dispatches `getUpcomingEvents(now)` on mount so event data is available app-wide as soon as the app loads (feeds `Home`, `PaymentHistory`, stats, etc.)
- Renders a global `<Toaster />` (top-right, from `react-hot-toast`) for all toast notifications.

## Page Details

### `Home.jsx`
- Fetches/derives event stats (`totalSeats`, `keySpeakersCount`, `freeEventsCount`, `totalCredits`) via `useMemo` over the Redux `events.events` array.
- Manages event filtering locally (`filters` state) — filters by location, date, speciality, price, credits.
- Handles the "guarded registration" flow: if a user clicks register while unauthenticated, opens its own `AuthModal`, remembers the `pendingEvent`, and — on successful login — automatically re-opens the registration modal for that event (`handleAuthSuccess`).
- Renders `EventDetails` (single event view) or the event grid (`EventCard` list) depending on `selectedEvent`.

### `Doctors.jsx`
- Dispatches `getUsers()` on mount to populate `state.users.users`.
- Toggles between the doctor grid (`DoctorCard`) and a detail view (`DoctorProfile`) based on local `selectedDoctor` state.

### `OrganizerDashboard.jsx`
- Sidebar with collapsible state (`collapsed`), links to the 4 organizer sub-routes via `NavLink` + `<Outlet />`.
- Displays the logged-in organizer's name (`user.prefix user.firstName`).

### `ProtectedRoute.jsx`
- See guard details above.

