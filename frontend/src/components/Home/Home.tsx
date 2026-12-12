import { useModal } from "../../hooks/useModal";
import ChatInput from "../ChatInput/ChatInput";
import Navbar from "../Navbar/Navbar";
import SignInModal from "../SignInModal/SignInModal";

export default function Home() {
  const { ref, open, close } = useModal();

  return (
    <div className="flex flex-col flex-1">
      <Navbar onSignInClick={open} />
      <h1 className="text-4xl font-semibold text-center my-auto">
        What do you want to know?
      </h1>
      <ChatInput onSignInClick={open} />
      <SignInModal ref={ref} onClose={close} />
    </div>
  );
}
