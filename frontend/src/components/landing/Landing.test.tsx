import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { Landing } from './Landing';

describe('Landing', () => {
  it('renders the placeholder copy', () => {
    render(<Landing />);

    expect(
      screen.getByText('Lorem ipsum dolor sit amet consectetur adipisicing elit')
    ).toBeInTheDocument();
  });
});
