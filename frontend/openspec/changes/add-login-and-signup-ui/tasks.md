# Tasks: Add login and signup UI

1. Create new AuthComponent
   - Generate `auth.component.ts`, `auth.component.html`, and `auth.component.css`
   - Implement component with @Input mode: 'login' | 'signup'
   - Add loading state and error handling properties
   - Create authenticate method that calls appropriate authService method

2. Update AuthComponent template
   - Design responsive layout with centered card
   - Add conditional rendering for login vs signup text
   - Include styled Google authentication button
   - Add loading spinner and error message areas
   - Include navigation links between login and signup modes

3. Update routing configuration
   - Modify `src/app/app.routes.ts` to use AuthComponent for both routes
   - Add route data to specify mode: `{ path: 'login', component: AuthComponent, data: { mode: 'login' } }`
   - Add route data for signup: `{ path: 'signup', component: AuthComponent, data: { mode: 'signup' } }`

4. Implement error handling
   - Catch authentication errors from AuthService
   - Display user-friendly error messages
   - Handle different error types (popup blocked, network issues, etc.)

5. Add loading states
   - Show loading spinner on button during auth process
   - Disable button to prevent multiple clicks
   - Clear loading state on completion

6. Style with Tailwind CSS
   - Apply Google branding guidelines
   - Ensure responsive design
   - Add hover effects and transitions
   - Make accessible with proper ARIA labels

7. Test and verify
   - Test both login and signup modes
   - Test successful authentication flow
   - Test error scenarios (cancel popup, network errors)
   - Verify responsive design
   - Ensure accessibility compliance

8. Remove old components (optional)
   - Delete LoginComponent and SignupComponent files
   - Update any references to use new AuthComponent
