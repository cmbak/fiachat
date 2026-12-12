import { RefObject } from "react";
import { X } from "lucide-react";
import Modal from "../Modal/Modal";
import Button from "../Button/Button";

interface SignInModalProps {
  ref: RefObject<HTMLDialogElement | null>;
  onClose: () => void;
}

export default function SignInModal({ ref, onClose }: SignInModalProps) {
  return (
    <Modal ref={ref}>
      <div className="p-8 flex flex-col gap-4 rounded-md">
        <div className="flex items-center justify-between mt-2">
          <h2 className="font-semibold text-2xl">Sign in</h2>
          <button
            type="button"
            aria-label="Close"
            className="cursor-pointer"
            onClick={onClose}
          >
            <X aria-hidden="true" />
          </button>
        </div>
        <p>Sign in to ask your questions and save your chat history</p>
        <Button text="Sign in with Google" colour="Green" className="" />
      </div>
    </Modal>
  );
}
