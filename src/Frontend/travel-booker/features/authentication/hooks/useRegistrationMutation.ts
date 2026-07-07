import { useMutation } from '@tanstack/react-query';
import UserRegistrationPayloadType from '../types/UserRegistrationPayloadType';
import userAuthenticationService from '@/features/authentication/api/userAuthenticationService';
import { AxiosError } from 'axios';
import { REGISTER_KEY } from '@/features/authentication/constants/mutationKeys';
import { useToastNotificationActions } from '../../../common/context/ToastNotificationContext';
import { USER_REGISTRATION_ERROR_MESSAGES } from '@/features/authentication/constants/errorMessages';
import { useRouter } from 'next/navigation';

const useRegistrationMutation = () => {
  const router = useRouter();

  const { displayError } = useToastNotificationActions();

  const mutation = useMutation({
    mutationKey: [REGISTER_KEY],
    mutationFn: (payload: UserRegistrationPayloadType) =>
      userAuthenticationService.register(payload),
    onSuccess: () => {
      router.push('register/success');
    },
    onError: (err: AxiosError) => {
      if (err.response?.status === 409) {
        displayError(USER_REGISTRATION_ERROR_MESSAGES.EMAIL_EXISTS);
      } else {
        displayError(USER_REGISTRATION_ERROR_MESSAGES.GENERIC);
      }
    },
  });

  return mutation;
};

export default useRegistrationMutation;
