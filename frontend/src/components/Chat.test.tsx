import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { Chat } from './Chat';
import { useAuth } from '../context/AuthContext';
import { postQuery } from '../api/queryClient';
import type { User } from 'firebase/auth';

vi.mock('../context/AuthContext', () => ({
  useAuth: vi.fn(),
}));

vi.mock('../api/queryClient', () => ({
  postQuery: vi.fn(),
}));

function renderSignedIn() {
  (useAuth as ReturnType<typeof vi.fn>).mockReturnValue({
    user: { uid: '1' } as User,
    login: vi.fn(),
    signup: vi.fn(),
    logout: vi.fn(),
  });
  return render(<Chat />);
}

describe('Chat', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('test_submit_empty_input_does_not_send_request_or_add_message', () => {
    // Arrange
    renderSignedIn();
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.click(button);

    // Assert
    expect(postQuery).not.toHaveBeenCalled();
  });

  it('test_submit_question_sends_request_and_renders_answer', async () => {
    // Arrange
    (postQuery as ReturnType<typeof vi.fn>).mockResolvedValue('The stewards took no action.');
    renderSignedIn();
    const input = screen.getByPlaceholderText('Ask about a stewarding decision...');
    const button = screen.getByRole('button', { name: 'Send' });

    // Act
    fireEvent.change(input, { target: { value: 'What happened at Turn 3?' } });
    fireEvent.click(button);

    // Assert
    expect(screen.getByText('What happened at Turn 3?')).toBeInTheDocument();
    expect(postQuery).toHaveBeenCalledWith('What happened at Turn 3?');
    await waitFor(() =>
      expect(screen.getByText('The stewards took no action.')).toBeInTheDocument()
    );
  });

  it('test_question_in_flight_shows_loading_indicator_and_disables_input', async () => {
    // Arrange
    let resolveAnswer: (value: string) => void = () => {};
    (postQuery as ReturnType<typeof vi.fn>).mockReturnValue(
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

  it('test_request_fails_shows_error_state_without_crashing', async () => {
    // Arrange
    (postQuery as ReturnType<typeof vi.fn>).mockRejectedValue(new Error('network error'));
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
