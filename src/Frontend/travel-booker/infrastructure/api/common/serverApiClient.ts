import axios from 'axios';
import { cookies } from 'next/headers';

export async function createServerApiClient() {
  const cookieStore = await cookies();

  return axios.create({
    baseURL: process.env.NEXT_PUBLIC_API_URL,
    timeout: process.env.NODE_ENV === 'development' ? 0 : 3000,
    headers: {
      Cookie: cookieStore.toString(),
    },
  });
}
