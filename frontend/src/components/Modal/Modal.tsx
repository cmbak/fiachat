import { RefObject } from "react";

interface ModalProps {
  ref: RefObject<HTMLDialogElement | null>;
}

export default function Modal({ ref }: ModalProps) {
  return (
    <dialog ref={ref} className="flex m-auto">
      wow
    </dialog>
  );
}
