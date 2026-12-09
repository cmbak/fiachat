import ChatInput from "../ChatInput/ChatInput";
import Navbar from "../Navbar/Navbar";

export default function Home() {
  return (
    <div>
      <Navbar />
      <h1 className="text-4xl font-semibold">What do you want to know?</h1>
      <ChatInput />
    </div>
  );
}
