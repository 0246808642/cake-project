const API_BASE_URL = 'http://localhost:5149/api';

/**
 * Custom fetch wrapper that automatically injects the Authorization Bearer token
 * and handles base responses.
 */
export async function apiFetch<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
  const token = localStorage.getItem('@LojaBolo:token');
  
  const headers = new Headers(options.headers || {});
  
  // Set JSON content type if body is present and not FormData
  if (options.body && !(options.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  // Inject JWT
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(data?.message || `HTTP Error: ${response.status}`);
  }

  return data;
}
