# Proposal: Add login and signup UI

## Summary

Create a unified authentication component that handles both login and signup flows with improved user interface for Google authentication, including loading states, error handling, better styling, and user feedback.

## What

- Create a new `AuthComponent` that replaces separate login and signup components
- Component accepts a `mode` input ('login' or 'signup') to customize the UI and messaging
- Update routing to use the same component for both `/login` and `/signup` routes
- Add loading indicators during authentication process
- Implement error message display for authentication failures
- Add success feedback and navigation after successful authentication
- Apply consistent, modern styling using Tailwind CSS
- Improve accessibility and user experience

## Why

- The current login and signup components have identical authentication logic (both use Google Auth popup)
- Firebase authentication handles both login and signup with the same method
- Combining into one component reduces code duplication and maintenance
- Provides a consistent authentication experience while allowing different messaging for login vs signup
- Improved UI/UX will enhance user engagement and provide better guidance
- Error handling is essential for a good authentication experience
- Consistent styling will make the app look more professional

## Scope

### In scope

- New unified AuthComponent with mode-based customization
- Enhanced button styling and layout for Google authentication
- Loading spinners and disabled states during auth process
- Error message display for failed authentications
- Success states and automatic navigation
- Responsive design with Tailwind CSS
- Accessibility improvements (ARIA labels, focus management)
- Updated routing configuration

### Out of scope

- Adding email/password authentication (sticking to Google Auth)
- Modifying the Firebase authentication logic
- Adding additional social login providers
- Password reset or account management features

## Success criteria

- Single AuthComponent renders appropriate UI based on mode (login/signup)
- Google sign-in buttons have improved styling and hover effects
- Loading states are shown during authentication attempts
- Clear error messages appear for authentication failures
- Successful authentication shows feedback and redirects appropriately
- UI is responsive and visually consistent
- Component integrates properly with the existing AuthService
- Routing works for both /login and /signup paths
