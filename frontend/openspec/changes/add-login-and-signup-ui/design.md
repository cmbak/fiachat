# Design: Add login and signup UI

## User flow

### Unified Auth flow

- User navigates to `/login` or `/signup`
- Same AuthComponent renders with mode-specific UI
- Page displays styled Google authentication button with appropriate text
- User clicks button, loading state activates
- Google popup appears for authentication
- On success: redirect to home/dashboard with success message
- On failure: display error message on the page

## Component structure

### AuthComponent

- Input: mode ('login' | 'signup') - determines UI text and behavior
- Properties: loading (boolean), errorMessage (string)
- Methods:
  - async authenticate(): calls authService.login() or signup() based on mode, handles success/error
  - Handle authentication result and update UI state
- Template: conditional rendering based on mode

## Routing and access

- Updated routes in `src/app/app.routes.ts`:
  - `{ path: 'login', component: AuthComponent, data: { mode: 'login' } }`
  - `{ path: 'signup', component: AuthComponent, data: { mode: 'signup' } }`
- Public routes, no guards needed
- Component reads mode from route data

## UI

### Login mode

- Centered card layout with app branding
- Google sign-in button with "Sign in with Google" text
- Loading spinner overlay on button during authentication
- Error message area below button (red text)
- Link to signup: "Don't have an account? Sign up"

### Signup mode

- Centered card layout with app branding
- Google sign-up button with "Sign up with Google" text
- Loading spinner overlay on button during registration
- Error message area below button
- Link to login: "Already have an account? Sign in"

### Styling

- Use Tailwind CSS for responsive design
- Google brand colors and styling guidelines
- Consistent spacing, shadows, and rounded corners
- Mode-specific button text and link text
- Mobile-friendly layout
- Dark/light mode support if applicable

## Constraints

- Must use existing AuthService with GoogleAuthProvider
- Keep authentication logic unchanged (both login/signup methods are identical)
- No additional auth methods (email/password)
- Single component handles both modes
- Use Angular best practices for async operations and error handling
- Route data determines component behavior
