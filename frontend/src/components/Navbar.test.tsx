import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { Navbar } from './Navbar';
import { useAuth } from '../context/AuthContext';
import type { User } from 'firebase/auth';

vi.mock('../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('Navbar', () => {
  it('test_signed_out_renders_title_and_auth_buttons', () => {
    // Arrange
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({
      user: null,
      login: vi.fn(),
      signup: vi.fn(),
      logout: vi.fn(),
    });

    // Act
    render(<Navbar />);

    // Assert
    expect(screen.getByText('FIA Chat')).toBeInTheDocument();
    expect(screen.getByText('Log in with Google')).toBeInTheDocument();
    expect(screen.getByText('Signup with Google')).toBeInTheDocument();
  });

  it('test_signed_in_renders_sign_out_control', () => {
    // Arrange
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({
      user: { uid: '1' } as User,
      login: vi.fn(),
      signup: vi.fn(),
      logout: vi.fn(),
    });

    // Act
    render(<Navbar />);

    // Assert
    expect(screen.getByText('Sign out')).toBeInTheDocument();
  });
});
