import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, act, fireEvent } from '@testing-library/react';
import { AuthProvider, useAuth } from './AuthContext';
import { signInWithPopup, signOut, type User } from 'firebase/auth';

const authStateListeners: Array<(user: User | null) => void> = [];

vi.mock('firebase/auth', () => ({
  GoogleAuthProvider: vi.fn(),
  signInWithPopup: vi.fn(),
  signOut: vi.fn(),
  onAuthStateChanged: vi.fn((_auth: unknown, callback: (user: User | null) => void) => {
    authStateListeners.push(callback);
    return () => {
      const index = authStateListeners.indexOf(callback);
      if (index >= 0) authStateListeners.splice(index, 1);
    };
  }),
}));

vi.mock('../firebase', () => ({
  auth: { useDeviceLanguage: vi.fn() },
}));

function emitAuthState(user: User | null): void {
  act(() => {
    authStateListeners.forEach((listener) => listener(user));
  });
}

function Probe() {
  const { user } = useAuth();
  if (user === undefined) return <span>unknown</span>;
  if (user === null) return <span>signed-out</span>;
  return <span>{`signed-in:${user.uid}`}</span>;
}

describe('AuthProvider / useAuth', () => {
  beforeEach(() => {
    authStateListeners.length = 0;
    vi.clearAllMocks();
  });

  it('test_initial_render_is_unknown_state', () => {
    // Arrange
    render(
      <AuthProvider>
        <Probe />
      </AuthProvider>
    );

    // Act / Assert
    expect(screen.getByText('unknown')).toBeInTheDocument();
  });

  it('test_firebase_reports_user_updates_to_signed_in', () => {
    // Arrange
    render(
      <AuthProvider>
        <Probe />
      </AuthProvider>
    );

    // Act
    emitAuthState({ uid: 'abc123' } as User);

    // Assert
    expect(screen.getByText('signed-in:abc123')).toBeInTheDocument();
  });

  it('test_firebase_reports_no_user_updates_to_signed_out', () => {
    // Arrange
    render(
      <AuthProvider>
        <Probe />
      </AuthProvider>
    );

    // Act
    emitAuthState(null);

    // Assert
    expect(screen.getByText('signed-out')).toBeInTheDocument();
  });

  it('test_login_popup_cancelled_state_stays_signed_out', async () => {
    // Arrange
    (signInWithPopup as ReturnType<typeof vi.fn>).mockRejectedValueOnce(
      new Error('popup closed by user')
    );
    let capturedLogin: (() => Promise<void>) | undefined;

    function Capture() {
      const { login } = useAuth();
      capturedLogin = login;
      return <Probe />;
    }

    render(
      <AuthProvider>
        <Capture />
      </AuthProvider>
    );
    emitAuthState(null);

    // Act
    await act(async () => {
      await expect(capturedLogin!()).rejects.toThrow();
    });

    // Assert
    expect(screen.getByText('signed-out')).toBeInTheDocument();
  });

  it('test_logout_calls_firebase_sign_out', () => {
    // Arrange
    function Capture() {
      const { logout } = useAuth();
      return <button onClick={() => void logout()}>logout</button>;
    }

    render(
      <AuthProvider>
        <Capture />
      </AuthProvider>
    );

    // Act
    fireEvent.click(screen.getByText('logout'));

    // Assert
    expect(signOut).toHaveBeenCalled();
  });

  it('test_auth_state_change_propagates_to_all_consumers', () => {
    // Arrange
    function Consumer({ label }: { label: string }) {
      const { user } = useAuth();
      return <span data-testid={label}>{user ? user.uid : 'unknown'}</span>;
    }

    render(
      <AuthProvider>
        <Consumer label="a" />
        <Consumer label="b" />
      </AuthProvider>
    );

    // Act
    emitAuthState({ uid: 'xyz' } as User);

    // Assert
    expect(screen.getByTestId('a').textContent).toBe('xyz');
    expect(screen.getByTestId('b').textContent).toBe('xyz');
  });
});
