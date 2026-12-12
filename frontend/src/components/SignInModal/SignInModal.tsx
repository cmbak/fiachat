import { RefObject } from "react";
import { X } from "lucide-react";
import Modal from "../Modal/Modal";

interface SignInModalProps {
  ref: RefObject<HTMLDialogElement | null>;
  onClose: () => void;
}

export default function SignInModal({ ref, onClose }: SignInModalProps) {
  return (
    <Modal ref={ref}>
      <div>
        <div className="flex items-center justify-between">
          <h2>Sign in</h2>
          <button
            type="button"
            aria-label="Close"
            className="cursor-pointer"
            onClick={onClose}
          >
            <X aria-hidden="true" />
          </button>
        </div>
        <p>Sign in to send your question and save your chat history</p>
        <p>Sign in with Google</p>
      </div>
    </Modal>
  );
}
