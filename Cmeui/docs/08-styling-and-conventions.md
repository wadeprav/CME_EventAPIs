# 08 — Styling & Conventions

## Styling Approach

- **Tailwind CSS v4** via `@tailwindcss/postcss` plugin (`postcss.config.js`) and `tailwind.config.js`.
- Global styles: `src/index.css` (imported in `main.jsx`) and `src/styles/globals.css`.
- Utility-first classes are used almost exclusively — very little custom CSS outside of ag-grid theme overrides (inline `<style>` blocks in `MyCme.jsx`, `Registrations.jsx`, `Payments.jsx`, `PaymentHistory.jsx` to restyle the `ag-theme-alpine` grid look-and-feel to match the app's rounded/soft design language).
- Design language: rounded-2xl/3xl cards, soft shadows, slate/indigo/emerald/rose color palette, uppercase tracking-widest micro-labels (`text-[10px] font-black uppercase tracking-widest`) used pervasively for section labels and badges.

## Naming Conventions & Known Quirks

- **Folder typo**: `src/components/orginizer/` should be `organizer` — be careful with import paths; this is intentional-as-is in the current codebase (do not "fix" without updating all imports across `App.jsx`, `OrganizerDashboard.jsx`, etc.).
- **Casing inconsistency**: `CmecreditBadge` is imported in `EventCard.jsx` as `from "./CmecreditBadge"` but the actual file is `CmeCreditBadge.jsx`. This works on case-insensitive filesystems (macOS default) but **will break on case-sensitive filesystems** (Linux CI/production builds) — flagged as a potential build risk.
- **Import casing**: `axiosinstance.js` (lowercase "instance") vs. conventional `axiosInstance.js` — consistent throughout the codebase as lowercase, just note when creating new files that reference it.
- Components generally use default exports; only `EventCard` is wrapped in `React.memo`.
- Redux slices follow the standard RTK pattern: `createSlice` + `createAsyncThunk`, default-exporting the reducer and named-exporting actions/thunks.

## Linting

`eslint.config.js` (flat config, ESLint 9) includes:
- `@eslint/js` recommended rules
- `eslint-plugin-react-hooks`
- `eslint-plugin-react-refresh` (Vite fast-refresh compliance)

Run via `npm run lint`.

## Known Gaps / Technical Debt (for future contributors)

1. **JWT expiry not validated** (`redux/auth/helpers.js#isTokenValid` always returns `true`).
2. **Two AuthModal instances** with independent state (`App.jsx` and `Home.jsx`) — could be consolidated into a single global modal driven by a shared UI-state slice.
3. **Mixed data-fetching**: some features go through Redux thunks, others call `axiosInstance` directly in `useEffect` (see [04-state-management.md](./04-state-management.md)).
4. **Two axios instances** with different baseURLs and auth behavior (`axiosinstance.js` vs. the standalone client in `usersApi.js`).
5. **`getFinalFeeInfo` ignores its `category` parameter** — always uses `fees[0]`. If multi-category fee selection based on user role is intended, this needs revisiting.
6. **Case-sensitive import bug risk**: `CmecreditBadge` vs `CmeCreditBadge.jsx` filename mismatch.
7. **Sample/fallback data masking failures**: `eventsApi.js` and `usersApi.js` silently swallow errors and return mock data — can hide real backend/network issues during QA.
8. **Unused/legacy dependency**: `sonner` is in `devDependencies` but the app uses `react-hot-toast` everywhere reviewed — verify if `sonner` is still needed.
9. **`console.log` statements** left in several places (`App.jsx`, `AddCme.jsx`, `Doctors.jsx`, `OrganizerDashboard.jsx`, `PaymentForm.jsx`) — should be cleaned up before production hardening.

