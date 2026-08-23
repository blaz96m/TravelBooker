import { useToastNotificationActions } from '@/common/context/ToastNotificationContext';
import userAuthenticationService from '@/features/authentication/api/userAuthenticationService';
import { REVERIFICATION_KEY } from '@/features/authentication/constants/mutationKeys';
import { UserLoginPayload } from '@/features/authentication/types/UserLoginPayload';
import { useMutation } from '@tanstack/react-query';
import { useTranslations } from 'next-intl';

const useResendVerificationMutation = (
  disableResendBtn: () => void,
) => {
  const { displayError, displaySuccess } =
    useToastNotificationActions();
  const t = useTranslations(
    'AUTH.LOGIN.VERIFICATION_PENDING.NOTIFICATIONS',
  );

  const mutation = useMutation({
    mutationKey: [REVERIFICATION_KEY],
    mutationFn: (email: string) =>
      userAuthenticationService.resendVerification({
        payload: { email },
      }),
    onError: () => {
      displayError(t('ERROR'));
    },
    onSuccess: () => {
      disableResendBtn();
      displaySuccess(t('SUCCESS'));
    },
  });

  return mutation;
};

export default useResendVerificationMutation;
