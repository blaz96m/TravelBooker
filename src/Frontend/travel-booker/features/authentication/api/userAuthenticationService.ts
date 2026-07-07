import apiClient from '@/infrastructure/api/common/apiClient';
import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';

const userAuthenticationService = {
  register: async (payload: UserRegistrationPayloadType) =>
    await apiClient.post('/user-account/register', payload),
};

export default userAuthenticationService;
