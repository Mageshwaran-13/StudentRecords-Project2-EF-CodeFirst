# Meridian — Student Academic Records Frontend

## Stack
- React 18 + Vite
- Axios for API requests
- Jest + React Testing Library for frontend tests

## Run the backend
Open `Backend/StudentRecords.API/StudentRecords.API.sln` in Visual Studio.
Select **IIS Express** and start the API. The frontend is configured for:
`https://localhost:44382/api`

If your IIS Express HTTPS port changes, update `VITE_API_BASE_URL` in `.env`.

## Run the frontend
Open a terminal in this `Frontend` directory and run:

```bash
npm install
npm run dev
```

Open the local URL printed by Vite (normally `http://localhost:5173`).

## Run frontend tests

```bash
npm test
```

Two Jest + React Testing Library tests are included:
1. Sign-in view and switch to account registration.
2. Successful Teacher login, role-specific workspace, and record action visibility.

## Roles and functionality
- Both roles can register and sign in.
- JWT is stored in browser local storage and attached to API requests through an Axios interceptor.
- Students can view only the records returned for their account by the secured API.
- Teachers can view all records and create, edit, and delete academic records.
- The Teacher create form accepts a Student ID because the current backend does not expose a student-directory endpoint.
- Signing out clears the stored token and user profile.

## Design
The interface uses a midnight-navy, refined-teal, and champagne accent palette with responsive layouts, custom dashboard cards, accessible form labels, and a responsive records table.

## Important
The API's CORS policy allows the Vite development origins `http://localhost:5173` and `http://127.0.0.1:5173`. Do not remove this policy while running the separate development servers.
