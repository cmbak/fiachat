import { describe, it, expect } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import Home from './Home';

function getSignInDialog(): HTMLDialogElement {
  return screen.getByRole('dialog', { hidden: true }) as HTMLDialogElement;
}

describe('Home sign in modal', () => {
  it('keeps the sign in modal closed on load', () => {
    // Arrange
    render(<Home />);

    // Act
    const dialog = getSignInDialog();

    // Assert
    expect(dialog).not.toHaveAttribute('open');
  });

  it('opens the sign in modal when the navbar sign in button is clicked', () => {
    // Arrange
    render(<Home />);

    // Act
    fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

    // Assert
    expect(getSignInDialog()).toHaveAttribute('open');
  });

  it('opens the sign in modal when the ask button is clicked', () => {
    // Arrange
    render(<Home />);

    // Act
    fireEvent.click(screen.getByRole('button', { name: 'Ask' }));

    // Assert
    expect(getSignInDialog()).toHaveAttribute('open');
  });
});
