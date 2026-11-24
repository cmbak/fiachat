import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { App } from './App';
import { useAuth } from './context/AuthContext';

vi.mock('./context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('App', () => {
  it('test_root_route_renders_navbar_and_landing_content', () => {
    // Arrange
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({
      user: null,
      login: vi.fn(),
      signup: vi.fn(),
      logout: vi.fn(),
    });

    // Act
    render(
      <MemoryRouter initialEntries={['/']}>
        <App />
      </MemoryRouter>
    );

    // Assert
    expect(screen.getByText('FIA Chat')).toBeInTheDocument();
    expect(
      screen.getByText('Lorem ipsum dolor sit amet consectetur adipisicing elit')
    ).toBeInTheDocument();
  });

  it('test_chat_route_renders_navbar_and_chat_view', () => {
    // Arrange
    (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({
      user: null,
      login: vi.fn(),
      signup: vi.fn(),
      logout: vi.fn(),
    });

    // Act
    render(
      <MemoryRouter initialEntries={['/chat']}>
        <App />
      </MemoryRouter>
    );

    // Assert
    expect(screen.getByText('FIA Chat')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Ask about a stewarding decision...')).toBeInTheDocument();
  });
});
