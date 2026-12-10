import { useRef } from "react";
import Button from "../Button/Button";
import Modal from "../Modal/Modal";

export default function Navbar() {
  const modalRef = useRef<HTMLDialogElement>(null);

  function handleClick() {
    modalRef.current?.showModal();
  }

  return (
    <nav className="border-b-2 border-gray-300 flex place-content-between items-center px-6 py-2">
      <h1 className="text-lg font-semibold">Formula Q&A</h1>
      <Button text="Sign in" colour="White" onClick={handleClick} />
      <Modal ref={modalRef}>
        <div>
          <div>
            <h2>Sign in</h2>
          </div>
          <p>Sign in to send your question and save your chat history</p>
          <p>Sign in with Google</p>
        </div>
      </Modal>
    </nav>
  );
}
