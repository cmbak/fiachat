# Design: add-auth-button

## User flow

### Authentication flow

- User sees an authentication button on the main page or relevant component
- User clicks the button
- Google popup appears for authentication
- Firebase automatically determines if it's login or signup based on user existence
- On success: redirect to home/dashboard with success message

## Component structure

### AuthButtonComponent

- Methods:
  - async authenticate(): calls authService.login() which handles both login/signup via Google popup
- Template: button that triggers authentication

## UI

### Authentication button

- Styled Google sign-in button with "Sign in with Google" text (since it handles both)
- Responsive design with Tailwind CSS
- Accessible with proper ARIA labels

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
