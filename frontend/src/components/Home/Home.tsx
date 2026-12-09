import ChatInput from "../ChatInput/ChatInput";
import Navbar from "../Navbar/Navbar";

export default function Home() {
  return (
    <div className="flex flex-col flex-1">
      <Navbar />
      <h1 className="text-4xl font-semibold text-center my-auto">
        What do you want to know?
      </h1>
      <ChatInput />
    </div>
  );
}
