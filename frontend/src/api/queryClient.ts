import axios from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '';

export async function postQuery(question: string): Promise<string> {
  const response = await axios.post<string>(`${API_BASE_URL}/query`, { question });
  return response.data;
}
