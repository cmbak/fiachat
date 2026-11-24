import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { Navbar } from './Navbar';
import { useAuth } from '../../context/AuthContext';
import { mockAuthValue } from '../../test-utils';
import type { User } from 'firebase/auth';

vi.mock('../../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('Navbar', () => {
  it('renders the title and login controls when signed out', () => {
    // Arrange
    vi.mocked(useAuth).mockReturnValue(mockAuthValue({ user: null }));

    // Act
    render(<Navbar />);

    // Assert
    expect(screen.getByText('FIA Chat')).toBeInTheDocument();
    expect(screen.getByText('Log in with Google')).toBeInTheDocument();
    expect(screen.getByText('Signup with Google')).toBeInTheDocument();
  });

  it('renders a sign-out control when signed in', () => {
    // Arrange
    vi.mocked(useAuth).mockReturnValue(mockAuthValue({ user: { uid: '1' } as User }));

    // Act
    render(<Navbar />);

    // Assert
    expect(screen.getByText('Sign out')).toBeInTheDocument();
  });
});
