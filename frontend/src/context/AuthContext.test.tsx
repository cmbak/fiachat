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

function AuthStateView() {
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

  it('starts in the unknown state before firebase resolves', () => {
    // Arrange
    render(
      <AuthProvider>
        <AuthStateView />
      </AuthProvider>
    );

    // Act / Assert
    expect(screen.getByText('unknown')).toBeInTheDocument();
  });

  it('updates to signed-in once firebase reports a user', () => {
    // Arrange
    render(
      <AuthProvider>
        <AuthStateView />
      </AuthProvider>
    );

    // Act
    emitAuthState({ uid: 'abc123' } as User);

    // Assert
    expect(screen.getByText('signed-in:abc123')).toBeInTheDocument();
  });

  it('updates to signed-out when firebase reports no user', () => {
    // Arrange
    render(
      <AuthProvider>
        <AuthStateView />
      </AuthProvider>
    );

    // Act
    emitAuthState(null);

    // Assert
    expect(screen.getByText('signed-out')).toBeInTheDocument();
  });

  it('stays signed-out when the login popup is cancelled', async () => {
    // Arrange
    vi.mocked(signInWithPopup).mockRejectedValueOnce(new Error('popup closed by user'));
    let capturedLogin: (() => Promise<void>) | undefined;

    function Capture() {
      const { login } = useAuth();
      capturedLogin = login;
      return <AuthStateView />;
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

  it('calls firebase sign-out on logout', () => {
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

  it('propagates an auth state change to every consumer', () => {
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
