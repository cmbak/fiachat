import { useState, type FormEvent } from 'react';
import { useAuth } from '../../context/AuthContext';
import { Modal } from '../modal/Modal';
import { AuthButton } from '../auth-button/AuthButton';
import { AuthMode } from '../../types/AuthMode';
import { postQuery } from '../../api/queryClient';

interface ChatMessage {
  id: string;
  sender: 'user' | 'ai';
  text: string;
  status?: 'pending' | 'error';
}

export function Chat() {
  const { user } = useAuth();
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [inputText, setInputText] = useState('');
  const [isSending, setIsSending] = useState(false);

  async function sendMessage() {
    const question = inputText.trim();
    if (!question || isSending) {
      return;
    }

    const pendingId = crypto.randomUUID();
    setMessages((prev) => [
      ...prev,
      { id: crypto.randomUUID(), sender: 'user', text: question },
      { id: pendingId, sender: 'ai', text: '', status: 'pending' },
    ]);
    setInputText('');
    setIsSending(true);

    try {
      const answer = await postQuery(question);
      setMessages((prev) =>
        prev.map((message) =>
          message.id === pendingId ? { id: pendingId, sender: 'ai', text: answer } : message
        )
      );
    } catch {
      setMessages((prev) =>
        prev.map((message) =>
          message.id === pendingId
            ? {
                id: pendingId,
                sender: 'ai',
                text: 'Something went wrong. Please try again.',
                status: 'error',
              }
            : message
        )
      );
    } finally {
      setIsSending(false);
    }
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    void sendMessage();
  }

  const disabled = !user;

  return (
    <div className="flex-1 flex flex-col">
      {!user && (
        <Modal buttonId="auth-modal" showOnOpen={true}>
          <p>Login or signup to continue</p>
          <AuthButton mode={AuthMode.Login} />
          <AuthButton mode={AuthMode.Signup} />
        </Modal>
      )}

      <div className="flex flex-1 flex-col gap-2 p-4">
        {messages.map((message) => (
          <div key={message.id} className={`flex message-${message.sender}`}>
            <div
              className={`max-w-md p-3 rounded-xl ${
                message.status === 'error' ? 'bg-red-200 text-red-900' : 'bg-red-400'
              }`}
            >
              {message.status === 'pending' ? 'Thinking…' : message.text}
            </div>
          </div>
        ))}
      </div>

      <form onSubmit={handleSubmit} className="flex py-3 px-3 gap-2">
        <input
          type="text"
          value={inputText}
          onChange={(event) => setInputText(event.target.value)}
          placeholder="Ask about a stewarding decision..."
          className="flex-1 rounded border border-gray-300 px-3 text-gray-600"
          disabled={disabled || isSending}
        />
        <button
          type="submit"
          className="bg-red-400 rounded px-6 py-3"
          disabled={disabled || isSending}
        >
          Send
        </button>
      </form>
    </div>
  );
}
