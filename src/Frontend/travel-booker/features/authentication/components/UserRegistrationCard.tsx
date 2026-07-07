import AppLogo from '@/common/components/AppLogo';
import Card from '@/common/components/Card';
import UserRegistrationForm from '@/features/authentication/components/UserRegistrationForm';
import Link from 'next/link';

const UserRegistrationCard = () => {
  return (
    <Card>
      <Card.Header showSeperator={false}>
        <Link href="/" className="auth-card__brand">
          <AppLogo />
          <span className="auth-card__brand-name">Travel Booker</span>
        </Link>
      </Card.Header>

      <Card.Body>
        <h1 className="text-2xl font-bold text-blue-950 tracking-tight mb-3">
          Create your account
        </h1>
        <p className="text-sm text-gray-500 mb-7">
          Start your journey with Travel Booker today.
        </p>
        <UserRegistrationForm />
      </Card.Body>

      <Card.Footer>
        <p className="auth-form__footer">
          Already have an account? <Link href="/login">Sign in</Link>
        </p>
      </Card.Footer>
    </Card>
  );
};

export default UserRegistrationCard;
