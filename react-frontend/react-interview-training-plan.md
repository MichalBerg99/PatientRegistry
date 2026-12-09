# React Interview Training Plan

All tasks use your **PatientRegistry API** (`backend/`).

## 0. Setup

### Start the API
Start Postgres with `docker compose up` from the repo root, or run only the db service. Then start the API:
```bash
cd backend/src/PatientRegistry.Api && dotnet run --launch-profile http   # → http://localhost:5063
```

### Create the React app
```bash
npm create vite@latest react-training -- --template react-ts
cd react-training && npm install
```

### Vite proxy (avoids CORS)
The API only allows CORS from `http://localhost:4200`, while Vite runs on `5173`. Add a proxy in `vite.config.ts` so the browser calls the same origin:
```ts
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: { '/api': 'http://localhost:5063' },
  },
})
```
Now `fetch('/api/patients')` works without any changes to the backend. *Interview question: explain why this solves CORS.*

### API reference
| Method | Endpoint | Body | Notes |
|---|---|---|---|
| POST | `/api/auth/login` | `{ username, password }` | → `{ accessToken, expiresAt, username, role }` |
| GET | `/api/patients?search=` | – | Requires a token. Returns a list |
| GET | `/api/patients/{id}` | – | 404 if not found |
| POST | `/api/patients` | `{ name, dateOfBirth }` | 201, 400 on validation error |
| POST | `/api/patients/{id}/conditions` | `{ name }` | 409 if the condition already exists |
| DELETE | `/api/patients/{id}/conditions/{conditionId}` | – | 204 |
| DELETE | `/api/patients/{id}` | – | **Admin only**. Returns 403 for a regular user |

Send the token on every request with the header `Authorization: Bearer <accessToken>`.
Test users are `admin / Admin123!` (Admin) and `user / User123!` (User).

### Types (create `src/types.ts`)
```ts
export interface Condition { id: string; name: string }
export interface Patient {
  id: string; name: string; dateOfBirth: string; age: number; conditions: Condition[]
}
export interface LoginResponse { accessToken: string; expiresAt: string; username: string; role: 'Admin' | 'User' }
```

**How to train:** Timebox each task (shown in brackets). Say your reasoning out loud as you would in the interview. Finish a working version first, then refactor.

---

# Part A — Fundamentals (local data)

Sections 1–5 use a hard-coded `Patient[]` array in the same shape as the API, so you can focus on React itself.

## 1. Components, Props & JSX

**Concept:** Components are functions that return JSX. **Props** are read-only inputs passed from a parent to a child, and data flows *down*. Use `children` for composition.

**Task (20 min):** Build a `PatientCard` that takes a `patient: Patient` prop. It shows the name, the age and the date of birth formatted as `dd.mm.yyyy` with `toLocaleDateString('nb-NO')`, plus the conditions as small "tags". Show "No registered conditions" when the list is empty. Render three hard-coded cards.

**Bonus:** Create a generic `Card` component that uses `children`, and build `PatientCard` on top of it.

### `function` vs arrow components
```tsx
function PatientCard({ patient }: Props) { ... }          // function declaration
const PatientCard = ({ patient }: Props) => { ... };      // arrow function
```
For React they behave the same: hooks, props and re-renders work identically. The differences are JavaScript and TypeScript details:

| | `function` | Arrow |
|---|---|---|
| **Hoisting** | Hoisted, so it can be used above where it's defined in the file | Not hoisted. Using it before the `const` line throws an error |
| **Default export** | `export default function App() {}` in one line | Needs `const App = ...` and then a separate `export default App` |
| **Generics in `.tsx`** | `function List<T>(...)` | Needs `<T,>` with a trailing comma, because `<T>` is parsed as JSX |
| **Typing** | Annotate the props: `({ x }: Props)` | Can also use `const C: React.FC<Props> = ...`. It's less common today |
| **Implicit return** | No | `() => <div/>` returns the JSX without `return` |
| **`this`** | Has its own `this` | Inherits `this` from the surrounding scope, which doesn't matter in function components |

**What to say in an interview:** "There's no functional difference for React; it's a style choice. I follow the team's convention and stay consistent." The React docs use `function` for components and arrow functions for event handlers and callbacks inside them.

**Mini-task (5 min):** Write a generic `List<T>` component both ways in a `.tsx` file and see the `<T,>` issue for yourself.

---

## 2. State with `useState`

**Concept:** State is data that changes over time and causes a re-render when it changes. Treat state as **immutable**: use spread, `map` and `filter`, never `push`. When the next state depends on the previous one, use the functional updater: `setX(prev => ...)`.

**Task (20 min):** Store the patients in `useState`. Add a "Remove" button to each card that removes the patient locally. Add a header that shows "X patients".

**Bonus:** Add a "+3 test patients" button that calls `setPatients` three times in a row. Explain why you need the functional updater here.

---

## 3. Rendering Lists & Keys

**Concept:** Render arrays with `.map()`. Each item needs a **stable, unique `key`**, such as `patient.id`. Don't use the array index for lists that can be reordered or filtered.

**Task (20 min):** Render the patients as a `<table>`. Add a "Shuffle" button and an uncontrolled `<input>` (a note field) on each row. Type something in a row, then shuffle, first with `key={index}` and then with `key={p.id}`. Explain the difference you see.

---

## 4. Forms & Controlled Inputs

**Concept:** In a **controlled** input, React state owns the value (`value` + `onChange`). Handle submit with `onSubmit` and `e.preventDefault()`. Validate the input, show error messages, and use `<label htmlFor>`.

**Task (30 min):** Build a `PatientForm` with the same validation rules as the backend:
- `name`: required, at most 100 characters, must not be only whitespace
- `dateOfBirth`: required and must not be in the future

Show errors when a field loses focus (on blur) and when the form is submitted. Disable the submit button while the form is invalid. Make the component reusable through an `onSubmit(data)` prop, because you'll connect it to the API later.

---

## 5. Lifting State Up

**Concept:** When siblings need the same data, move the state to their **closest common parent**. Pass the data down and pass callbacks (`onSelect`, `onAddCondition`) back up.

**Task (30 min):** Build a master–detail view with `PatientList` on the left and `PatientDetails` on the right. Clicking a patient shows its details. In the details panel, you can add a condition with a text field and a button, and remove one with an ✕ on the tag. The change must show up in the list immediately. Stop duplicates case-insensitively, just as the backend does.

---

# Part B — Talking to the API

## 6. Fetching Data with `useEffect` + Auth

**Concept:** `useEffect` synchronizes a component with the outside world. Follow these rules:
- The **dependency array** must include every value the effect uses.
- Return a **cleanup** function. Use `AbortController` to cancel a request when the component unmounts or its dependencies change.
- Always handle the **loading**, **error** and **empty** states.
- `fetch` does **not** throw on 4xx or 5xx responses. You must check `res.ok` yourself.

**Task 6a (20 min) — Login:**
Build a `LoginForm` that POSTs to `/api/auth/login`. Store the `LoginResponse` in state. Show "Invalid username or password" on a 401. Disable the button while the request is running.

**Task 6b (30 min) — API client:**
Write `src/api.ts` with a typed helper:
```ts
async function apiFetch<T>(path: string, token: string, init?: RequestInit): Promise<T>
```
The helper must:
- add `Authorization` and `Content-Type: application/json` headers,
- throw an `ApiError` (with a `status` field) when `!res.ok`,
- handle `204 No Content`, which has no body to parse.

**Task 6c (30 min) — Patient list:**
After login, fetch `GET /api/patients` and render the list with loading, error and empty states. On a 401, for example when the token has expired, log the user out. Add a "Retry" button for the error state.

**Task 6d (20 min) — Race condition:**
Clicking a patient fetches `GET /api/patients/{id}`. Click quickly between patients, and make sure that only the last click "wins". Use `AbortController` in the cleanup. Show "Patient not found" on a 404.

---

## 7. Search with Debounce (server-side) + Client-side Sorting

**Concept:** Don't store values in state that can be **calculated**, such as a sorted list. **Debounce** input that triggers network requests so you don't send one request per keystroke.

**Task (35 min):**
- Add a search field that calls `GET /api/patients?search=...`, debounced by 300 ms.
- Show a small "Searching…" indicator without hiding the current list.
- Sort by name or age by clicking the column headers, toggling ascending and descending. Do the sorting on the client and compute the sorted list during render (optionally with `useMemo`).
- Add client-side pagination with 5 rows per page. Reset to page 1 when the search changes.

**Bonus:** Sync the search with the URL (`?search=...`) so that refreshing the page keeps it.

---

## 8. Custom Hooks

**Concept:** A function named `useSomething` that calls other hooks. Use it to extract **reusable stateful logic**. Hooks must be called at the top level, never inside conditions or loops.

**Task (30 min):** Create:
- `useDebounce(value, delay)`
- `useFetch<T>(path)` that returns `{ data, loading, error, refetch }`. It gets the token from auth and uses `AbortController` internally.
- `usePatients(search)` built on top of `useFetch`

Refactor sections 6 and 7 to use them. The components should end up almost free of fetch logic.

---

## 9. Mutations — Create, Update, Delete

**Concept:** Reads (GET) and writes (POST/DELETE) need different handling. After a write, you need to update the UI in one of three ways:
1. **Refetch** the list. This is simple but costs an extra request.
2. **Update local state** with the response from the server.
3. **Optimistic update:** update the UI immediately and roll back if the request fails.

Also handle the "submitting" state, disable buttons while a request is running, and show the server's error messages (400/409).

**Task 9a (25 min) — Create:** Connect `PatientForm` from section 4 to `POST /api/patients`. On success (201), add the patient to the list. Show the text from a 400 response in the form. *Tip: `dateOfBirth` from `<input type="date">` is `"YYYY-MM-DD"`, which the API accepts.*

**Task 9b (25 min) — Conditions:** In the details view, add a condition with `POST /api/patients/{id}/conditions` and use the response, which is the updated patient. Show the message from a **409** for duplicates. Remove a condition with `DELETE .../conditions/{conditionId}` as an **optimistic update** that rolls back if the request fails.

**Task 9c (20 min) — Delete + roles:** Add a delete button with a confirmation dialog. Only show the button when `role === 'Admin'`, and still handle a **403** gracefully in case it happens. Log in as `user` to test this. After deleting, navigate back to the list.

---

## 10. `useReducer` for Complex State

**Concept:** When state has many related fields or transitions, a **reducer** `(state, action) => newState` makes updates predictable and testable.

**Task (30 min):** Rewrite the patient state as a reducer:
```ts
type Action =
  | { type: 'loaded'; patients: Patient[] }
  | { type: 'added'; patient: Patient }
  | { type: 'updated'; patient: Patient }
  | { type: 'removed'; id: string }
```
Use it together with the API calls from section 9.

---

## 11. Context API — Auth

**Concept:** Context shares data with many components without passing props down through each level. It suits global data like the logged-in user. Every consumer re-renders when the context value changes.

**Task (30 min):** Create an `AuthProvider` with these values: `{ user, token, role, login, logout }`.
- Store the token in `localStorage` so the user stays logged in after a refresh. Check `expiresAt` and log out automatically when the token has expired.
- Add a `useAuth()` hook that throws an error when it's used outside the provider.
- Show "Logged in as X (Admin)" and a log-out button in the header.
- Make `apiFetch` and `useFetch` get the token from the context.

*Interview question: what are the trade-offs of storing the token in `localStorage` instead of in memory or an httpOnly cookie?*

---

## 12. Routing (React Router)

**Concept:** Client-side routing maps URLs to components. The key pieces are `<Routes>`, `<Route>`, `<Link>`, `useParams` and `useNavigate`, plus protected routes.

**Task (30 min):** `npm i react-router-dom`. Create these routes:
- `/login`
- `/patients` for the list with search
- `/patients/new` for the form, which navigates to `/patients/{id}` after saving
- `/patients/:id` for details, fetched by id
- `*` for a 404 page

Wrap everything except `/login` in a `<ProtectedRoute>` that redirects to `/login`. After login, send the user back to the page they were trying to reach.

---

## 13. Performance & Re-renders

**Concept:** A component re-renders when its state changes, its parent re-renders or a context it uses changes. `React.memo` skips the re-render if the props haven't changed. `useCallback` and `useMemo` keep references stable between renders. Measure before optimizing.

**Task (25 min):** Create many patients, for example by looping `POST` calls in a script or by duplicating them locally. Add `console.log` in `PatientRow`. Check whether every row re-renders when you type in the search field or open the details view. Fix it with `React.memo` and `useCallback`, then explain why the fix works.

---

## 14. React Query (TanStack Query) — "how you'd do it in production"

**Concept:** React Query handles caching, deduplication, refetching, and loading and error states for server state. It replaces most of the `useEffect` fetch code you wrote yourself. You call `useQuery` for reads and `useMutation` + `invalidateQueries` for writes.

**Task (40 min):** `npm i @tanstack/react-query`. Rewrite:
- `usePatients(search)` with `useQuery({ queryKey: ['patients', search], ... })`
- `usePatient(id)` with `useQuery`
- create, delete and add/remove condition with `useMutation`, invalidating `['patients']` on success

Compare the amount of code with your own version from section 8. You should be able to explain *why* React Query helps.

---

## 15. Testing (Vitest + React Testing Library)

**Concept:** Test **behavior the user sees**, not implementation details. Prefer queries like `getByRole` and `getByLabelText`, and use `userEvent`. Mock the network instead of calling the real API.

**Task (40 min):** `npm i -D vitest @testing-library/react @testing-library/user-event @testing-library/jest-dom jsdom msw`
- `PatientForm`: submitting an empty form shows errors, and a future date gives an error.
- `PatientList`: shows a loading state and then the patients. Mock `GET /api/patients` with **MSW** (Mock Service Worker) or `vi.spyOn(globalThis, 'fetch')`.
- Show an error message when the API returns 500.
- Hide the delete button for the `User` role.

---

## 16. Debug Challenge (common interview format)

**Task (20 min):** Find and fix all the bugs:

```tsx
function PatientList({ token }) {
  const [patients, setPatients] = useState([]);
  const [search, setSearch] = useState("");

  useEffect(() => {
    fetch(`/api/patients?search=${search}`, {
      headers: { Authorization: token },
    })
      .then(r => r.json())
      .then(setPatients);
  });

  const addCondition = async (patient, name) => {
    await fetch(`/api/patients/${patient.id}/conditions`, {
      method: "POST",
      body: JSON.stringify({ name }),
    });
    patient.conditions.push({ name });
    setPatients(patients);
  };

  return (
    <div>
      <input value={search} onChange={e => setSearch(e.target.value)} />
      {patients.map((p, i) => (
        <div onClick={() => addCondition(p, "Diabetes")}>{p.name}</div>
      ))}
    </div>
  );
}
```
<details><summary>Hints</summary>
No dependency array means the effect runs after every render and causes an infinite loop · No debounce · `search` isn't encoded (`encodeURIComponent`) · Missing the `Bearer ` prefix · Missing `Content-Type: application/json` on the POST · `res.ok` is never checked, so a 401 or 409 is treated as success · State is mutated with `push`, so React doesn't re-render · The local condition has no `id`, so use the server response · Missing `key` · A `div` with `onClick` isn't accessible, so use a `button` · No loading or error state · No AbortController, so there's a race condition when searching · No types
</details>

---

## 17. Capstone — Mock Interview (90 min, timed)

**Task:** Build a **Patient Registry** frontend from scratch against the API:
1. Login with a protected route, logout and token persistence
2. A patient list with debounced server-side search, client-side sorting, and loading, error and empty states
3. A detail page (`/patients/:id`) with conditions that you can add (handle 409) and remove
4. Register a patient with validation that matches the backend
5. Delete a patient (Admin only) with a confirmation dialog
6. At least 2 tests with a mocked API
7. Basic accessibility: labels, `button` rather than `div`, and focus handling after navigation

Afterwards, spend 5 minutes explaining out loud: what you would improve (React Query, pagination on the server, error boundaries, a refresh token), the trade-offs you made, and how the app connects to the .NET backend.

---

## Suggested Schedule

| Day | Sections |
|---|---|
| 1 | 0–3 |
| 2 | 4–5 |
| 3 | 6 |
| 4 | 7–9 |
| 5 | 10–12 |
| 6 | 13–16 |
| 7 | 17 (timed mock) |

## Quick-review questions to answer out loud
- What's the difference between `function` and arrow components?
- What's the difference between state and props?
- Why do lists need keys?
- When does `useEffect` run, and what is the cleanup for?
- Why doesn't `fetch` throw on a 404? How do you handle errors from the API?
- How do you prevent race conditions when fetching data?
- What is CORS, and how does the Vite proxy solve it?
- Should you refetch, update local state or update optimistically after a mutation?
- When would you use `useReducer` instead of `useState`? Context instead of a state library? React Query?
- What triggers a re-render? When do `memo`, `useMemo` and `useCallback` help?
- Where should a JWT be stored, and what are the trade-offs?
