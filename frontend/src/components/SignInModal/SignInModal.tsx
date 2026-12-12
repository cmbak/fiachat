import { RefObject } from "react";
import Modal from "../Modal/Modal";

interface SignInModalProps {
  ref: RefObject<HTMLDialogElement | null>;
}

export default function SignInModal({ ref }: SignInModalProps) {
  return (
    <Modal ref={ref}>
      <div>
        <div>
          <h2>Sign in</h2>
        </div>
        <p>Sign in to send your question and save your chat history</p>
        <p>Sign in with Google</p>
      </div>
    </Modal>
  );
}
