import { Routes, Route } from 'react-router-dom';
import { Navbar } from './components/navbar/Navbar';
import { Chat } from './components/chat/Chat';
import { Landing } from './components/landing/Landing';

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
