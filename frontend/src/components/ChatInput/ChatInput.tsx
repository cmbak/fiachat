import Button from "../Button/Button";

export default function ChatInput() {
  return (
    <div className="flex gap-2 px-4 py-2">
      <input
        type="text"
        className="bg-white flex-1 px-2 py-3"
        placeholder="Why were so many people speeding in Monaco?"
      ></input>
      <Button text="Ask" />
    </div>
  );
}
