import { apiClient } from '@/lib/apiClient';
import { AdminLoginResponse } from '@/types/admin/auth';

export async function loginAdmin(email: string, password: string): Promise<AdminLoginResponse> {
  return apiClient<AdminLoginResponse>(`${process.env.NEXT_PUBLIC_ADMIN_API_URL}/login`, {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
}
