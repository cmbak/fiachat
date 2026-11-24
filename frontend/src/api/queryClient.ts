const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '';

export async function postQuery(question: string): Promise<string> {
  const response = await fetch(`${API_BASE_URL}/query`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ question }),
  });

  if (!response.ok) {
    throw new Error(`Query failed with status ${response.status}`);
  }

  return (await response.json()) as string;
}
