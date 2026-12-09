interface ButtonProps {
  text: string;
}

export default function Button({ text }: ButtonProps) {
  return (
    <button className="bg-white px-3 py-1.5 border-2 text-sm border-black rounded-lg cursor-pointer">
      {text}
    </button>
  );
}
