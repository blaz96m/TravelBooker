'use client';
import PageLayout from '@/common/components/layout/PageLayout';
import { useTranslations } from 'next-intl';
import { useEffect, useState } from 'react';
import createLocalStorageService from '@/common/utils/localStorageFactory';
import { AUTH_SECTION } from '@/common/constants/localStorageSections';
import { UNVERIFIED_USER_KEY } from '@/features/authentication/constants/localStorageKeys';
import { UTCDate } from '@date-fns/utc';
import { isBefore } from 'date-fns';
import { useToastNotificationActions } from '@/common/context/ToastNotificationContext';
import { useRouter } from 'next/navigation';
import ResendVerification from '@/features/authentication/components/ResendVerification';
import { useIsMutating } from '@tanstack/react-query';
import { REVERIFICATION_KEY } from '@/features/authentication/constants/mutationKeys';

const localStorageService = createLocalStorageService<UnverifiedUser>(
  AUTH_SECTION,
  UNVERIFIED_USER_KEY,
);

const UserLoginPendingVerification = () => {
  const router = useRouter();
  const [
    isUserAuthenticationComplete,
    setIsUserAuthenticationComplete,
  ] = useState(false);

  const t = useTranslations();
  const { displayError } = useToastNotificationActions();

  useEffect(() => {
    const currentTimeUtc = new UTCDate();
    const existingUnverifiedUser = localStorageService.get();
    if (
      !existingUnverifiedUser ||
      isBefore(existingUnverifiedUser.expirtesAt, currentTimeUtc)
    ) {
      if (existingUnverifiedUser) {
        localStorageService.remove();
      }
      displayError(t('COMMON.ERROR_MESSAGES.UNAUTHORIZED'));
      router.replace('/login');
      return;
    }
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setIsUserAuthenticationComplete(true);
  }, []);

  const isLoading =
    useIsMutating({ mutationKey: [REVERIFICATION_KEY] }) > 0;

  if (!isUserAuthenticationComplete) {
    return null;
  }

  return (
    <PageLayout
      className="flex justify-center items-center"
      isLoading={isLoading}
    >
      <div className="flex flex-col items-center justify-center text-center max-w-lg">
        <h1 className="text-4xl font-bold text-blue-950 tracking-tight mb-10">
          {t('AUTH.LOGIN.VERIFICATION_PENDING.TITLE')}
        </h1>
        <p className="text-med text-muted mb-2">
          {t('AUTH.LOGIN.VERIFICATION_PENDING.NO_LINK')}
        </p>
        <ResendVerification />
      </div>
    </PageLayout>
  );
};

export default UserLoginPendingVerification;
