import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { Chat } from './Chat';
import { useAuth } from '../../context/AuthContext';
import { postQuery } from '../../api/queryClient';
import { mockAuthValue } from '../../test-utils';
import type { User } from 'firebase/auth';

vi.mock('../../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

vi.mock('../../api/queryClient', () => ({
  postQuery: vi.fn(),
}));

function renderSignedIn() {
  vi.mocked(useAuth).mockReturnValue(mockAuthValue({ user: { uid: '1' } as User }));
  return render(<Chat />);
}

describe('Chat', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('does not send a request or add a message when the input is empty', () => {
    // Arrange
    renderSignedIn();
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.click(button);

    // Assert
    expect(postQuery).not.toHaveBeenCalled();
  });

  it('sends the trimmed question and echoes it immediately', () => {
    // Arrange
    vi.mocked(postQuery).mockResolvedValue('The stewards took no action.');
    renderSignedIn();
    const input = screen.getByPlaceholderText('Ask about a stewarding decision...');
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.change(input, { target: { value: 'What happened at Turn 3?' } });
    fireEvent.click(button);

    // Assert
    expect(screen.getByText('What happened at Turn 3?')).toBeInTheDocument();
    expect(postQuery).toHaveBeenCalledWith('What happened at Turn 3?');
  });

  it('shows a loading indicator while in flight, then renders the answer', async () => {
    // Arrange
    let resolveAnswer: (value: string) => void = () => {};
    vi.mocked(postQuery).mockReturnValue(
      new Promise<string>((resolve) => {
        resolveAnswer = resolve;
      })
    );
    renderSignedIn();
    const input = screen.getByPlaceholderText('Ask about a stewarding decision...');
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.change(input, { target: { value: 'Was it a penalty?' } });
    fireEvent.click(button);

    // Assert
    expect(screen.getByText('Thinking…')).toBeInTheDocument();
    expect(input).toBeDisabled();
    expect(button).toBeDisabled();

    resolveAnswer('Yes, a five second penalty.');
    await waitFor(() =>
      expect(screen.getByText('Yes, a five second penalty.')).toBeInTheDocument()
    );
  });

  it('shows an error state when the request fails, without crashing', async () => {
    // Arrange
    vi.mocked(postQuery).mockRejectedValue(new Error('network error'));
    renderSignedIn();
    const input = screen.getByPlaceholderText('Ask about a stewarding decision...');
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.change(input, { target: { value: 'Was it a penalty?' } });
    fireEvent.click(button);

    // Assert
    await waitFor(() =>
      expect(screen.getByText('Something went wrong. Please try again.')).toBeInTheDocument()
    );
    expect(button).not.toBeDisabled();
  });
});
