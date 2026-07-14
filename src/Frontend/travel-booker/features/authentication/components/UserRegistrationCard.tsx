'use client';
import AppLogo from '@/common/components/AppLogo';
import Card from '@/common/components/Card';
import UserRegistrationForm from '@/features/authentication/components/UserRegistrationForm';
import { useTranslations } from 'next-intl';
import Link from 'next/link';

const UserRegistrationCard = () => {
  const t = useTranslations('AUTH.REGISTER');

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
          {t('HEADING')}
        </h1>
        <p className="text-sm text-gray-500 mb-7">
          {t('SUBHEADING')}
        </p>
        <UserRegistrationForm />
      </Card.Body>

      <Card.Footer>
        <p className="auth-form__footer">
          {t('FOOTER.PROMPT')} <Link href="/login">{t('FOOTER.LINK')}</Link>
        </p>
      </Card.Footer>
    </Card>
  );
};

export default UserRegistrationCard;
