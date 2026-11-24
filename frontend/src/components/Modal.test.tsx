import { describe, it, expect } from 'vitest';
import { render } from '@testing-library/react';
import { Modal } from './Modal';

describe('Modal', () => {
  it('test_show_on_open_true_opens_dialog_on_mount', () => {
    // Arrange / Act
    const { container } = render(
      <Modal buttonId="test-modal" showOnOpen={true}>
        <p>content</p>
      </Modal>
    );

    // Assert
    expect(container.querySelector('dialog')?.hasAttribute('open')).toBe(true);
  });

  it('test_show_on_open_false_dialog_stays_closed', () => {
    // Arrange / Act
    const { container } = render(
      <Modal buttonId="test-modal" showOnOpen={false}>
        <p>content</p>
      </Modal>
    );

    // Assert
    expect(container.querySelector('dialog')?.hasAttribute('open')).toBe(false);
  });

  it('test_renders_children_inside_dialog', () => {
    // Arrange / Act
    const { getByText } = render(
      <Modal buttonId="test-modal" showOnOpen={false}>
        <p>Login or signup to continue</p>
      </Modal>
    );

    // Assert
    expect(getByText('Login or signup to continue')).toBeInTheDocument();
  });
});
