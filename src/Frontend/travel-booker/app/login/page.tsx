import '@/common/styling/auth.css';
import Link from 'next/link';
import SchemaInputField from '@/common/components/form/FormInputElement';
import Button from '@/common/components/Button';
import AppLogo from '@/common/components/AppLogo';
import LoginForm from '@/features/authentication/components/LoginForm';

const LoginPage = () => {
  return (
    <div className="auth-page">
      <div className="auth-card">
        <Link href="/" className="auth-card__brand">
          <AppLogo />
          <span className="auth-card__brand-name">
            Travel Booker{' '}
          </span>
        </Link>

        <h1 className="text-2xl font-bold text-blue-950 mb-7 tracking-tight">
          Welcome back
        </h1>
        <p className="text-sm text-gray-500 mb-7">
          Sign in to continue your journey.
        </p>

        <LoginForm />
      </div>
    </div>
  );
};

export default LoginPage;
