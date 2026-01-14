import { ERROR } from '@/common/messages';

export async function apiClient<T>(url: string, options: RequestInit = {}): Promise<T> {
  const res = await fetch(url, {
    headers: { 'Content-Type': 'application/json', ...(options.headers || {}) },
    ...options,
  });

  if (!res.ok) {
    const error = await res.json().catch(() => ({}));
    throw new Error(error.message || ERROR.API_REQUEST_FAILED);
  }

  return res.json();
}
