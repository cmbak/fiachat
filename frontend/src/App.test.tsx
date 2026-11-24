import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { App } from './App';
import { useAuth } from './context/AuthContext';
import { mockAuthValue } from './test-utils';

vi.mock('./context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

describe('App', () => {
  beforeEach(() => {
    vi.mocked(useAuth).mockReturnValue(mockAuthValue());
  });

  it('renders the navbar and landing content on the root route', () => {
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

  it('renders the navbar and chat view on the chat route', () => {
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
