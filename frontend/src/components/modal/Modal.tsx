import { useEffect, useRef, type ReactNode } from 'react';

interface ModalProps {
  buttonId: string;
  showOnOpen: boolean;
  children: ReactNode;
}

export function Modal({ buttonId, showOnOpen, children }: ModalProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    if (showOnOpen) {
      dialogRef.current?.showModal();
    }
  }, [showOnOpen]);

  return (
    <dialog
      ref={dialogRef}
      id={buttonId}
      className="backdrop:backdrop-blur-xs p-4 flex flex-col gap-4 items-center fixed inset-0 m-auto w-fit h-fit"
    >
      {children}
    </dialog>
  );
}
