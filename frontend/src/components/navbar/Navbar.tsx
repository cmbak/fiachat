import { useAuth } from '../../context/AuthContext';
import { AuthButton } from '../auth-button/AuthButton';
import { AuthMode } from '../../types/AuthMode';

export function Navbar() {
  const { user, logout } = useAuth();

  return (
    <nav className="border-pink-500 border-4 flex justify-between px-4 py-3 bg-gray-950 text-white items-center">
      <h1 className="font-semibold">FIA Chat</h1>
      <ul className="flex gap-4">
        {user ? (
          <li>
            <button
              onClick={() => void logout()}
              className="px-4 py-2 rounded-xl border-gray-700 border cursor-pointer"
            >
              Sign out
            </button>
          </li>
        ) : (
          <>
            <li>
              <AuthButton mode={AuthMode.Login} />
            </li>
            <li>
              <AuthButton mode={AuthMode.Signup} />
            </li>
          </>
        )}
      </ul>
    </nav>
  );
}
