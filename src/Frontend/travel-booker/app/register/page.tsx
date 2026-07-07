import '@/common/styling/auth.css';
import { RegistrationContextProvider } from '@/features/authentication/context/RegistrationContext';
import UserRegistrationPage from '@/features/authentication/components/UserRegistrationPage';

const RegisterPage = () => {
  return (
    <RegistrationContextProvider>
      <UserRegistrationPage />
    </RegistrationContextProvider>
  );
};

export default RegisterPage;
