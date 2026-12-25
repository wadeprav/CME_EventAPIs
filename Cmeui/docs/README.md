# CME Frontend — Documentation

This `docs/` folder contains knowledge-base documentation for the **CME Frontend** application — a React-based web app for discovering, registering, and organizing Continuing Medical Education (CME) events, and browsing doctor profiles.

## Documents

| File | Description |
|---|---|
| [01-overview.md](./01-overview.md) | High-level project overview, tech stack, and goals |
| [02-architecture.md](./02-architecture.md) | Application architecture, folder structure, and data flow |
| [03-routing-and-pages.md](./03-routing-and-pages.md) | Routing setup, pages, and role-based access control |
| [04-state-management.md](./04-state-management.md) | Redux store, slices, and async thunks |
| [05-services-and-api.md](./05-services-and-api.md) | Axios instances, interceptors, and API service layer |
| [06-components.md](./06-components.md) | Component catalog grouped by feature domain |
| [07-features.md](./07-features.md) | Deep-dive into major features (auth, events, organizer dashboard, doctors, user profile) |
| [08-styling-and-conventions.md](./08-styling-and-conventions.md) | Styling approach (Tailwind), conventions, and known issues |
| [09-setup-and-deployment.md](./09-setup-and-deployment.md) | Local setup, scripts, and deployment (Netlify) |

## Quick Start

```bash
npm install
npm run dev
```

The app runs on Vite's default dev server (typically `http://localhost:5173`).

## At a Glance

- **Framework**: React 19 + Vite 7
- **Routing**: React Router v7
- **State**: Redux Toolkit (`@reduxjs/toolkit`, `react-redux`)
- **Styling**: Tailwind CSS v4
- **Data Grids**: AG Grid Community (organizer dashboards)
- **HTTP**: Axios with interceptors for JWT auth
- **Notifications**: `react-hot-toast`
- **Icons**: `lucide-react`
- **Carousel**: Swiper
- **Backend**: External REST API at `https://pravinwadeusa-001-site1.stempurl.com`
- **Deployment**: Netlify (SPA redirects configured in `netlify.toml`)

