'use client';
import PageLayout from '@/common/components/layout/PageLayout';
import PasswordRequirementsCard from '@/features/authentication/components/PasswordRequirementsCard';
import UserRegistrationCard from '@/features/authentication/components/UserRegistrationCard';
import { REGISTER_KEY } from '@/features/authentication/constants/mutationKeys';
import { useIsMutating } from '@tanstack/react-query';

const UserRegistrationPage = () => {
  const isLoading =
    useIsMutating({ mutationKey: [REGISTER_KEY] }) > 0;
  return (
    <PageLayout isLoading={isLoading}>
      <div className="auth-page">
        <div className="auth-layout">
          <UserRegistrationCard />
          <PasswordRequirementsCard />
        </div>
      </div>
    </PageLayout>
  );
};

export default UserRegistrationPage;
