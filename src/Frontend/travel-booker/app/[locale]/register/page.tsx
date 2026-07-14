import '@/common/styling/auth.css';
import { UserRegistrationContextProvider } from '@/features/authentication/context/UserRegistrationContext';
import UserRegistrationPage from '@/features/authentication/components/UserRegistrationPage';
import { setRequestLocale } from 'next-intl/server';

type Props = { params: Promise<{ locale: string }> };

const RegisterPage = async ({ params }: Props) => {
  const { locale } = await params;
  setRequestLocale(locale);

  return (
    <UserRegistrationContextProvider>
      <UserRegistrationPage />
    </UserRegistrationContextProvider>
  );
};

export default RegisterPage;
