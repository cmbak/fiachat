import Button from "../Button/Button";

interface NavbarProps {
  onSignInClick: () => void;
}

export default function Navbar({ onSignInClick }: NavbarProps) {
  return (
    <nav className="border-b-2 border-gray-300 flex place-content-between items-center px-6 py-2">
      <h1 className="text-lg font-semibold">Formula Q&A</h1>
      <Button text="Sign in" colour="White" onClick={onSignInClick} />
    </nav>
  );
}
