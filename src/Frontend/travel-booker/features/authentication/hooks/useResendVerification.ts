import { AUTH_SECTION } from '@/common/constants/localStorageSections';
import { useToastNotificationActions } from '@/common/context/ToastNotificationContext';
import useTimer from '@/common/hooks/useTimer';
import createLocalStorageService from '@/common/utils/localStorageFactory';
import {
  RESEND_VERIFICATION_PENDING_TIMER,
  UNVERIFIED_USER_KEY,
} from '@/features/authentication/constants/localStorageKeys';
import useResendVerificationMutation from '@/features/authentication/hooks/useResendVerificationMutation';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';
import { useEffect } from 'react';

const VERIFICATION_RESEND_COOLDOWN = 10;

const verificationTimerLocalStorageService =
  createLocalStorageService<number>(
    AUTH_SECTION,
    RESEND_VERIFICATION_PENDING_TIMER,
  );

const unverifiedUserLocalStorageService =
  createLocalStorageService<UnverifiedUser>(
    AUTH_SECTION,
    UNVERIFIED_USER_KEY,
  );

const onTimerDispose = (timer: number) => {
  console.log('CALLED', timer);
  if (timer > 0) {
    // Reset the timer after page navigate if the user hasn't waited for it to finish
    verificationTimerLocalStorageService.set(timer);
  } else {
    verificationTimerLocalStorageService.remove();
  }
};

const useResendVerification = () => {
  const t = useTranslations('COMMON.ERROR_MESSAGES');
  const {
    isTimerActive: isResendTimerActive,
    timer: resnedBtnDisabledCounter,
    setTimer,
  } = useTimer({ onDispose: onTimerDispose });

  useEffect(() => {
    const unfinishedVerificationTimer =
      verificationTimerLocalStorageService.get();
    if (unfinishedVerificationTimer) {
      setTimer(unfinishedVerificationTimer);
    }
  }, []);

  const router = useRouter();

  const { displayError } = useToastNotificationActions();

  const onVerificationResend = () =>
    setTimer(VERIFICATION_RESEND_COOLDOWN);

  const { isPending: isResendPending, mutate } =
    useResendVerificationMutation(onVerificationResend);

  const handleVerificationResend = () => {
    const unverifiedUser = unverifiedUserLocalStorageService.get();
    const userEmail = unverifiedUser?.email;
    if (userEmail) {
      mutate(userEmail);
    } else {
      displayError(t('UNAUTHORIZED'));
      router.push('login');
    }
  };

  const isResendDisabled = isResendPending || isResendTimerActive;

  return {
    resnedBtnDisabledCounter,
    isResendDisabled,
    handleVerificationResend,
    isResendTimerActive,
  };
};

export default useResendVerification;
