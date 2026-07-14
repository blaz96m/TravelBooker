import apiClient from '@/infrastructure/api/common/apiClient';
import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';
import { UserLoginPayload } from '@/features/authentication/types/UserLoginPayload';

const userAuthenticationService = {
  register: async (payload: UserRegistrationPayloadType) =>
    await apiClient.post('/user-account/register', payload),

  login: async (payload: UserLoginPayload) =>
    await apiClient.post('/user-account/login', payload),

  resendVerification: async (payload: { email: string }) =>
    await apiClient.post(
      '/user-account/resend-verification',
      payload,
    ),
};

export default userAuthenticationService;
