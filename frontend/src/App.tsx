import { Routes, Route } from "react-router-dom";
import Home from "./components/Home/Home";

export default function App() {
  return (
    <div className="flex flex-col h-screen">
      <main className="flex-1 flex flex-col bg-stone-100">
        <Routes>
          <Route path="/" element={<Home />} />
        </Routes>
      </main>
    </div>
  );
}
