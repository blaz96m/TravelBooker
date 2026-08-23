'use client';

import PageLayout from '@/common/components/layout/PageLayout';
import { AUTH_SECTION } from '@/common/constants/localStorageSections';
import createLocalStorageService from '@/common/utils/localStorageFactory';
import UserLoginCard from '@/features/authentication/components/UserLoginCard';
import { UNVERIFIED_USER_KEY } from '@/features/authentication/constants/localStorageKeys';
import { LOGIN_KEY } from '@/features/authentication/constants/mutationKeys';
import { UTCDate } from '@date-fns/utc';
import { useIsMutating } from '@tanstack/react-query';
import { isBefore } from 'date-fns';
import { useRouter } from 'next/navigation';
import { useEffect, useState } from 'react';

const localStorageService = createLocalStorageService<UnverifiedUser>(
  AUTH_SECTION,
  UNVERIFIED_USER_KEY,
);

const UserLoginPage = () => {
  const router = useRouter();
  const [displayLoginPage, setDisplayLoginPage] = useState(false);

  useEffect(() => {
    const currentTimeUtc = new UTCDate();
    const existingUnverifiedUser = localStorageService.get();
    if (existingUnverifiedUser) {
      if (
        !isBefore(existingUnverifiedUser.expirtesAt, currentTimeUtc)
      ) {
        router.replace('login/verification-pending');
        return;
      } else {
        localStorageService.remove();
        // eslint-disable-next-line react-hooks/set-state-in-effect
        setDisplayLoginPage(true);
      }
    } else {
      setDisplayLoginPage(true);
    }
  }, []);
  const isLoading = useIsMutating({ mutationKey: [LOGIN_KEY] }) > 0;

  if (!displayLoginPage) {
    return null;
  }

  return (
    <PageLayout isLoading={isLoading} className="bg-surface-muted">
      <div className="auth-page">
        <div className="auth-layout">
          <UserLoginCard />
        </div>
      </div>
    </PageLayout>
  );
};

export default UserLoginPage;
