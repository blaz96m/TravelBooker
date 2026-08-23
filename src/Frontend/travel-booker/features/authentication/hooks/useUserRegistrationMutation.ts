import { useMutation } from '@tanstack/react-query';
import UserRegistrationPayloadType from '../types/UserRegistrationPayloadType';
import userAuthenticationService from '@/features/authentication/api/userAuthenticationService';
import { AxiosError } from 'axios';
import { REGISTER_KEY } from '@/features/authentication/constants/mutationKeys';
import { useToastNotificationActions } from '../../../common/context/ToastNotificationContext';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';
import HTTP_STATUS_CODES from '@/common/constants/httpStatusCodes';

const useUserRegistrationMutation = () => {
  const router = useRouter();
  const t = useTranslations('AUTH.REGISTER.NOTIFICATIONS');

  const { displayError } = useToastNotificationActions();

  const mutation = useMutation({
    mutationKey: [REGISTER_KEY],
    mutationFn: (payload: UserRegistrationPayloadType) =>
      userAuthenticationService.register({ payload }),
    onSuccess: () => {
      router.push('register/success');
    },
    onError: (err: AxiosError) => {
      if (err.response?.status === HTTP_STATUS_CODES.CONFLICT) {
        displayError(t('ERROR.EMAIL_EXISTS'));
      } else {
        displayError(t('ERROR.GENERIC'));
      }
    },
  });

  return mutation;
};

export default useUserRegistrationMutation;
