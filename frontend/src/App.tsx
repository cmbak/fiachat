import { Routes, Route } from 'react-router-dom';
import { Navbar } from './components/Navbar';
import { Chat } from './components/Chat';

function Landing() {
  return (
    <div className="border-green-400 border-4 flex-1 flex flex-col justify-center text-center">
      <div>
        <h1 className="text-3xl">Lorem ipsum dolor sit amet consectetur adipisicing elit</h1>
        <h2 className="text-lg text-gray-500">Lorem ipsum dolor sit amet</h2>
      </div>
      <div className="flex justify-center items-center">
        <input type="text" className="py-2 bg-gray-700" placeholder="Login to start chatting" disabled />
        <span className="icon-[material-symbols-light--arrow-circle-up-rounded] text-3xl text-red-500" />
      </div>
    </div>
  );
}

export function App() {
  return (
    <div className="flex flex-col h-screen">
      <Navbar />
      <main className="bg-gray-950 text-white flex-1 flex flex-col">
        <Routes>
          <Route path="/" element={<Landing />} />
          <Route path="/chat" element={<Chat />} />
        </Routes>
      </main>
    </div>
  );
}
