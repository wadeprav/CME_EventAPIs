# 01 — Project Overview

## What is this project?

**CME Frontend** is a single-page application (SPA) for a medical events platform. It serves three primary user journeys:

1. **Doctors / Students (general users)** — Discover upcoming CME (Continuing Medical Education) events, filter/search them, view detailed event pages, and register (with payment proof submission).
2. **Doctors directory** — Browse a directory of doctors, view detailed profiles (specialties, ratings, experience, reviews).
3. **Organizers / Admins** — A protected dashboard to create/edit CME events, view/manage attendee registrations (mark attendance), and verify/manage payments.

## Tech Stack

| Concern | Library/Tool |
|---|---|
| UI Framework | React 19 |
| Build Tool | Vite 7 |
| Routing | react-router-dom v7 |
| Global State | Redux Toolkit + react-redux |
| HTTP Client | Axios (with request/response interceptors) |
| Styling | Tailwind CSS v4 (via `@tailwindcss/postcss`) |
| Data Grids | ag-grid-community / ag-grid-react (organizer tables) |
| Toasts | react-hot-toast (primary), sonner (devDependency, likely unused/legacy) |
| Icons | lucide-react |
| Carousel | swiper |
| Linting | ESLint 9 (flat config) with React Hooks + React Refresh plugins |

## User Roles

Defined in `src/pages/constants.js`:

```js
export const ROLES = {
  ADMIN: "ADMIN",
  ORGANIZER: "ORGANIZER",
  DOCTOR: "DOCTOR",
  STUDENT: "STUDENT",
};
```

- **ADMIN / ORGANIZER** — can access `/organizer/*` routes (protected).
- **DOCTOR / STUDENT** — general authenticated users; can register for CME events and view their profile/payment history.
- **Unauthenticated visitors** — can browse events and doctors, but must log in/register (via `AuthModal`) to register for an event or access protected routes.

## Backend API

The app talks to two backend base URLs (inconsistently — see [05-services-and-api.md](./05-services-and-api.md)):

- Primary: `https://pravinwadeusa-001-site1.stempurl.com` (used by `axiosinstance.js`, which has interceptors for JWT auth)
- Secondary (users API only): `https://pravinwadeusa-001-site1.stempurl.com/apii` (a separate raw `axios.create()` in `usersApi.js`, **not** wired to the auth interceptor)

Most API calls include graceful fallback to hardcoded **sample data** when the backend call fails — useful for demo/offline development but something to be aware of when debugging "why is data always the same".

## Key Entry Points

- `index.html` → `src/main.jsx` → `<Provider store={store}><BrowserRouter><App /></BrowserRouter></Provider>`
- `src/App.jsx` — defines the route tree and mounts the persistent `Navbar`, `AuthModal`, and `Toaster`.

