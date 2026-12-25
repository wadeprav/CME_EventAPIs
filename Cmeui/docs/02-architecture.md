# 02 — Architecture

## Folder Structure

```
src/
├── App.jsx                  # Route tree + shell (Navbar, AuthModal, Toaster)
├── main.jsx                 # App bootstrap (Redux Provider, BrowserRouter)
├── index.css / styles/globals.css
├── assets/                  # Static images (e.g., sample.jpg used as event placeholder)
├── components/
│   ├── AuthModal.jsx         # Login/Register modal (shared across app)
│   ├── NavBar.jsx            # Top navigation bar
│   ├── DoctorCard.jsx / DoctorProfile.jsx
│   ├── ImageWithFallback.jsx # <img> wrapper with error fallback SVG
│   ├── constants/            # Static text/labels (doctorProfile, eventDetails)
│   ├── events/                # Event-related UI (cards, carousel, filters, registration flow)
│   ├── orginizer/              # Organizer dashboard feature components (note: "orginizer" typo in folder name)
│   ├── ui/                     # Small reusable UI primitives (Avatar, Badge, Card, dropdowns, editors...)
│   ├── users/                  # User profile & payment history
│   └── utils/dataFormatter.js  # Shared formatting/derivation helpers
├── pages/
│   ├── Home.jsx                # Landing page: event discovery, stats, filters
│   ├── Doctors.jsx             # Doctors directory page
│   ├── OrganizerDashboard.jsx  # Layout w/ sidebar + <Outlet /> for nested organizer routes
│   ├── ProtectedRoute.jsx      # Role-based route guard
│   └── constants.js            # ROLES enum
├── redux/
│   ├── store.js                 # configureStore + interceptor wiring
│   ├── auth/                    # authSlice, authService (API calls), helpers (localStorage)
│   ├── events/                  # eventsSlice (list/stats), cmeRegistrationSlice (submit registration)
│   ├── organizer/OrganizerSlice.js  # selected CME + list of organizer's CME IDs
│   └── users/usersSlice.js      # doctors directory list
└── services/
    ├── axiosinstance.js         # Primary axios instance (baseURL + default headers)
    ├── axiosInterceptors.js     # Attaches JWT bearer token; handles 401 -> logout
    ├── eventsApi.js              # fetchUpcomingEvents, fetchEventStats (+ sample fallback data)
    ├── cmeRegistrationApi.js     # registerCME POST call
    └── usersApi.js               # fetchAllUsers (separate axios instance, + sample fallback data)
```

## High-Level Data Flow

```
User Action (click/submit)
        │
        ▼
React Component (dispatches thunk or calls handler)
        │
        ▼
Redux Thunk (createAsyncThunk) ── calls ──▶ Service function (axios call)
        │                                          │
        ▼                                          ▼
Reducer updates slice state              Axios Interceptor injects
        │                                 Authorization: bearer <token>
        ▼
Component re-renders via useSelector
```

## Composition Pattern

Most "big" feature components (e.g., `Home.jsx`, `EventDetails.jsx`, `AddCme.jsx`, `PaymentHistory.jsx`) are composed of many small presentational components:

- **Container/Page components** (`pages/*`, top-level `components/orginizer/*`) — own state, fetch data via Redux thunks or direct axios calls, and orchestrate child components.
- **Presentational components** (`components/ui/*`, `components/events/*` sub-parts like `EventImage`, `Meta`, `Avatar`, `ScheduleItem`, `SpeakerCard`) — pure, prop-driven, reusable.

## Notable Architectural Observations

1. **Mixed data-fetching strategies**: Some features use Redux thunks + slices (events, users, auth, cmeRegistration), while others (organizer's `MyCme`, `Registrations`, `Payments`, `PaymentHistory`) call `axiosInstance` directly inside `useEffect` without going through Redux. This is an inconsistency to keep in mind when extending features.
2. **Two axios instances**: `services/axiosinstance.js` (interceptor-wired, used almost everywhere) vs. a local `axios.create()` inside `services/usersApi.js` (different baseURL `/apii`, no auth header). This means doctor-listing calls are **not authenticated**.
3. **Sample/fallback data**: `eventsApi.js` and `usersApi.js` both catch failures and return hardcoded arrays, so UI always renders something even if the backend is down. This can mask real API errors during development.
4. **Organizer feature is CME-ID driven**: `OrganizerSlice` stores `cmeIds` (list of the organizer's CME event IDs) after `MyCme.jsx` loads events; `Registrations.jsx` and `Payments.jsx` both read `state.organizer.cmeIds` to build a CME selector UI, then fetch registration data per selected `cmeId`.
5. **AddCme.jsx doubles as Add + Edit form**: A single large component (`mode="add" | "edit"`) drives both the "Add CME" page and the `EditCmeModal` (opened from `MyCme.jsx`'s grid).

