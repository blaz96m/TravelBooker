import HTTP_STATUS_CODES from '@/common/constants/httpStatusCodes';
import { AUTH_SECTION } from '@/common/constants/localStorageSections';
import { useToastNotificationActions } from '@/common/context/ToastNotificationContext';
import createLocalStorageService from '@/common/utils/localStorageFactory';
import userAuthenticationService from '@/features/authentication/api/userAuthenticationService';
import { UNVERIFIED_USER_KEY } from '@/features/authentication/constants/localStorageKeys';
import { LOGIN_KEY } from '@/features/authentication/constants/mutationKeys';
import { UserLoginPayload } from '@/features/authentication/types/UserLoginPayload';
import { UTCDate } from '@date-fns/utc';
import { useMutation } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { add } from 'date-fns';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';

const localStorageService = createLocalStorageService(
  AUTH_SECTION,
  UNVERIFIED_USER_KEY,
);

const useUserLoginMutation = () => {
  const router = useRouter();
  const t = useTranslations('AUTH.LOGIN.NOTIFICATIONS');

  const { displayError } = useToastNotificationActions();

  const createUnverifiedUser = (email: string) => {
    const currTimeUtc = new UTCDate();
    const expiryTimeUtc = add(currTimeUtc, { hours: 1 });
    const unverifiedUser: UnverifiedUser = {
      email,
      expirtesAt: expiryTimeUtc,
    };
    return unverifiedUser;
  };

  const handleLoginError = (
    err: AxiosError,
    payload: UserLoginPayload,
  ) => {
    switch (err.response?.status) {
      case HTTP_STATUS_CODES.TOO_MANY_REQUESTS:
        return displayError(t('ERROR.UNAVAILABLE'));
      case HTTP_STATUS_CODES.FORBIDDEN:
        const unverifiedUser = createUnverifiedUser(payload.email);
        localStorageService.set(unverifiedUser);
        return router.replace('login/verification-pending');
      default:
        return displayError(t('ERROR.INVALID_CREDENTIALS'));
    }
  };

  const mutation = useMutation({
    mutationKey: [LOGIN_KEY],
    mutationFn: (payload: UserLoginPayload) =>
      userAuthenticationService.login({ payload }),
    onError: (err: AxiosError, payload) =>
      handleLoginError(err, payload),
  });

  return mutation;
};

export default useUserLoginMutation;
