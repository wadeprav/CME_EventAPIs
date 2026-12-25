# 09 — Setup & Deployment

## Prerequisites

- Node.js (recommended: latest LTS compatible with Vite 7 / React 19, e.g., Node 18+)
- npm (or another package manager, adjusted accordingly)

## Local Development

```bash
# Install dependencies
npm install

# Start the Vite dev server (with HMR)
npm run dev

# Lint the codebase
npm run lint

# Build a production bundle
npm run build

# Preview the production build locally
npm run preview
```

`npm run dev` starts Vite's dev server (default `http://localhost:5173`). No `.env` file is currently used — API base URLs are hardcoded directly in `src/services/axiosinstance.js` and `src/services/usersApi.js`. If environment-specific backends are needed, consider introducing Vite env variables (`import.meta.env.VITE_API_BASE_URL`) and a `.env`/`.env.production` setup.

## Backend Dependency

The app expects a REST backend reachable at:
```
https://pravinwadeusa-001-site1.stempurl.com
```
(and `.../apii` for the doctors endpoint specifically). If this backend is unreachable, most read operations gracefully fall back to hardcoded sample data (see [05-services-and-api.md](./05-services-and-api.md)), but write operations (login, register, CME create/update/delete, registration submission, attendance/payment updates) will fail with toast error notifications.

## Deployment (Netlify)

`netlify.toml`:
```toml
[[redirects]]
  from = "/*"
  to = "/index.html"
  status = 200
```

This is the standard SPA fallback rule so client-side routes (e.g., `/organizer/payments`) resolve correctly on full page loads/refreshes instead of 404ing.

There's also a `public/_redirects` file (Netlify's alternative redirect mechanism) — check both are in sync if modifying routing/deploy behavior.

Typical Netlify deployment settings:
- **Build command**: `npm run build`
- **Publish directory**: `dist`

## Build Output

Vite's default build outputs to `dist/`. `vite.config.js` currently only registers the `@vitejs/plugin-react` plugin — no path aliases, proxy config, or env-based conditional logic configured yet.

## Suggested Local Checklist Before Pushing Changes

1. `npm run lint` — fix any React Hooks / Refresh violations.
2. `npm run build` — ensure the production build succeeds (catches case-sensitivity import issues like the `CmecreditBadge` mismatch noted in [08-styling-and-conventions.md](./08-styling-and-conventions.md), which may only surface on case-sensitive CI/production filesystems).
3. Manually smoke-test the three core flows: (a) browse & filter events, (b) login/register + register for an event, (c) organizer CME create/edit/delete + registrations/payments management.

