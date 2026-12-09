type ButtonColour = "White" | "Green";

interface ButtonProps {
  text: string;
  colour: ButtonColour;
}

const colourClasses: Record<ButtonColour, string> = {
  White: "bg-white border-black text-black",
  Green: "bg-teal-700 border-green-900 text-white",
};

export default function Button({ text, colour }: ButtonProps) {
  return (
    <button
      className={`${colourClasses[colour]} px-3 py-1.5 border-2 text-sm rounded-lg cursor-pointer`}
    >
      {text}
    </button>
  );
}
