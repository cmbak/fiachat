import { vi } from 'vitest';
import type { AuthContextValue } from './context/AuthContext';

export function mockAuthValue(overrides: Partial<AuthContextValue> = {}): AuthContextValue {
  return {
    user: null,
    login: vi.fn(),
    signup: vi.fn(),
    logout: vi.fn(),
    ...overrides,
  };
}
