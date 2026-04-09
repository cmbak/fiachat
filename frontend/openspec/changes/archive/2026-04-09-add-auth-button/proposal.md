# Proposal: add-auth-button

## Summary

Create a simple authentication button component that triggers a Google login/signup popup, replacing the need for separate login and signup pages.

## What

- Create a new `AuthButtonComponent` that displays a button to initiate Google authentication
- Button triggers Google Auth popup for both login and signup (Firebase handles the distinction)
- Add success feedback and navigation after successful authentication
- Apply consistent, modern styling using Tailwind CSS
- Improve accessibility and user experience

## Why

- Simplify the authentication flow by removing separate routing for login/signup
- Firebase authentication handles both login and signup with the same popup method
- Reduces complexity by having a single button instead of multiple components/pages
- Provides a streamlined authentication experience
- Improved UI/UX will enhance user engagement
- Consistent styling will make the app look more professional

## Scope

### In scope

- New AuthButtonComponent with Google authentication trigger
- Enhanced button styling and layout
- Success states and automatic navigation
- Responsive design with Tailwind CSS
- Accessibility improvements (ARIA labels, focus management)

### Out of scope

- Adding email/password authentication (sticking to Google Auth)
- Modifying the Firebase authentication logic
- Adding additional social login providers
- Password reset or account management features
- Separate login/signup pages or routing
- Error handling or loading states

## Success criteria

- AuthButtonComponent renders a button that successfully triggers Google Auth popup
- Authentication completes successfully for both new and existing users
- Button is styled consistently with the app's design
