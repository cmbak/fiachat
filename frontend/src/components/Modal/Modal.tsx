import { PropsWithChildren, RefObject } from "react";

interface ModalProps {
  ref: RefObject<HTMLDialogElement | null>;
}

export default function Modal({
  ref,
  children,
}: PropsWithChildren<ModalProps>) {
  return (
    <dialog ref={ref} className="m-auto open:flex">
      {children}
    </dialog>
  );
}
