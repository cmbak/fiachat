type ButtonColour = "White" | "Green";

interface ButtonProps {
  text: string;
  colour: ButtonColour;
  onClick?: () => void;
}

const colourClasses: Record<ButtonColour, string> = {
  White: "bg-white border-black text-black hover:bg-black hover:text-white",
  Green: "bg-teal-700 border-green-900 text-white hover:bg-teal-800",
};

export default function Button({ text, colour, onClick }: ButtonProps) {
  return (
    <button
      className={`${colourClasses[colour]} px-3 py-1.5 border-2 text-sm rounded-lg cursor-pointer duration-200`}
      onClick={onClick}
    >
      {text}
    </button>
  );
}
