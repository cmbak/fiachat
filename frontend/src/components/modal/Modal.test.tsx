import { describe, it, expect } from 'vitest';
import { render } from '@testing-library/react';
import type { ReactNode } from 'react';
import { Modal } from './Modal';

function renderModal(showOnOpen: boolean, children: ReactNode) {
  return render(
    <Modal buttonId="test-modal" showOnOpen={showOnOpen}>
      {children}
    </Modal>
  );
}

describe('Modal', () => {
  it('opens the dialog on mount when showOnOpen is true', () => {
    const { container } = renderModal(true, <p>content</p>);

    expect(container.querySelector('dialog')?.hasAttribute('open')).toBe(true);
  });

  it('leaves the dialog closed when showOnOpen is false', () => {
    const { container } = renderModal(false, <p>content</p>);

    expect(container.querySelector('dialog')?.hasAttribute('open')).toBe(false);
  });

  it('renders its children inside the dialog', () => {
    const { getByText } = renderModal(false, <p>Login or signup to continue</p>);

    expect(getByText('Login or signup to continue')).toBeInTheDocument();
  });
});
