'use client';
import AppLogo from '@/common/components/AppLogo';
import Card from '@/common/components/Card';
import UserLoginForm from '@/features/authentication/components/UserLoginForm';
import { useTranslations } from 'next-intl';
import Link from 'next/link';

const UserLoginCard = () => {
  const t = useTranslations('AUTH.LOGIN');

  return (
    <Card>
      <Card.Header showSeperator={false}>
        <Link href="/" className="auth-card__brand">
          <AppLogo />
          <span className="auth-card__brand-name">Travel Booker</span>
        </Link>
      </Card.Header>

      <Card.Body>
        <h1 className="text-2xl font-bold text-blue-950 mb-7 tracking-tight">
          {t('HEADING')}
        </h1>
        <p className="text-sm text-gray-500 mb-7">
          {t('SUBHEADING')}
        </p>
        <UserLoginForm />
      </Card.Body>

      <Card.Footer>
        <p className="auth-form__footer">
          {t('FOOTER.PROMPT')}{' '}
          <Link href="/register">{t('FOOTER.LINK')}</Link>
        </p>
      </Card.Footer>
    </Card>
  );
};

export default UserLoginCard;
