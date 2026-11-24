import { describe, it, expect, vi } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { AuthButton } from './AuthButton';
import { AuthMode } from '../../types/AuthMode';
import { useAuth } from '../../context/AuthContext';
import { mockAuthValue } from '../../test-utils';

vi.mock('../../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('AuthButton', () => {
  it('calls login when clicked in login mode', () => {
    // Arrange
    const login = vi.fn();
    const signup = vi.fn();
    vi.mocked(useAuth).mockReturnValue(mockAuthValue({ login, signup }));
    render(<AuthButton mode={AuthMode.Login} />);

    // Act
    fireEvent.click(screen.getByRole('button'));

    // Assert
    expect(login).toHaveBeenCalled();
    expect(signup).not.toHaveBeenCalled();
  });

  it('calls signup when clicked in signup mode', () => {
    // Arrange
    const login = vi.fn();
    const signup = vi.fn();
    vi.mocked(useAuth).mockReturnValue(mockAuthValue({ login, signup }));
    render(<AuthButton mode={AuthMode.Signup} />);

    // Act
    fireEvent.click(screen.getByRole('button'));

    // Assert
    expect(signup).toHaveBeenCalled();
    expect(login).not.toHaveBeenCalled();
  });
});
