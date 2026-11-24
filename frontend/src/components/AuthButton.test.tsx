import { describe, it, expect, vi } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { AuthButton } from './AuthButton';
import { AuthMode } from '../types/AuthMode';
import { useAuth } from '../context/AuthContext';

vi.mock('../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('AuthButton', () => {
  it('test_login_mode_click_calls_login', () => {
    // Arrange
    const login = vi.fn();
    const signup = vi.fn();
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({ login, signup });
    render(<AuthButton mode={AuthMode.Login} />);

    // Act
    fireEvent.click(screen.getByRole('button'));

    // Assert
    expect(login).toHaveBeenCalled();
    expect(signup).not.toHaveBeenCalled();
  });

  it('test_signup_mode_click_calls_signup', () => {
    // Arrange
    const login = vi.fn();
    const signup = vi.fn();
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({ login, signup });
    render(<AuthButton mode={AuthMode.Signup} />);

    // Act
    fireEvent.click(screen.getByRole('button'));

    // Assert
    expect(signup).toHaveBeenCalled();
    expect(login).not.toHaveBeenCalled();
  });
});
