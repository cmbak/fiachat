import { useAuth } from '../../context/AuthContext';
import { AuthMode } from '../../types/AuthMode';

interface AuthButtonProps {
  mode: AuthMode;
}

export function AuthButton({ mode }: AuthButtonProps) {
  const { login, signup } = useAuth();

  const buttonText = mode === AuthMode.Login ? 'Log in with Google' : 'Signup with Google';

  async function handleClick(): Promise<void> {
    try {
      if (mode === AuthMode.Login) {
        await login();
      } else {
        await signup();
      }
    } catch (error) {
      console.log(error);
    }
  }

  return (
    <button
      onClick={() => void handleClick()}
      aria-label="Log in or signup with Google"
      className="bg-blue-500 hover:bg-blue-600 border border-transparent rounded-lg py-2.5 px-1.5 hover:cursor-pointer"
    >
      {buttonText}
    </button>
  );
}
