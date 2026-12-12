import Button from "../Button/Button";

interface ChatInputProps {
  onSignInClick: () => void;
}

export default function ChatInput({ onSignInClick }: ChatInputProps) {
  return (
    <div className="flex gap-2 px-4 py-2 mb-3">
      <input
        type="text"
        className="bg-white flex-1 px-2 py-3 border border-gray-300 rounded-md"
        placeholder="Why were so many people speeding in Monaco?"
        aria-label="Your question"
      ></input>
      <Button text="Ask" colour="Green" onClick={onSignInClick} />
    </div>
  );
}
