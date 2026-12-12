import { useRef } from "react";

export function useModal() {
  const ref = useRef<HTMLDialogElement>(null);

  function open() {
    ref.current?.showModal();
  }

  return { ref, open };
}
