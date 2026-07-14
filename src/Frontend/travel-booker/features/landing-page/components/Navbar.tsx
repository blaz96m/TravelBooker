import AppLogo from '@/common/components/AppLogo';
import { navLinks } from '@/features/landing-page/constants/navLinks';
import { getTranslations } from 'next-intl/server';
import Link from 'next/link';

const Navbar = async () => {
  const t = await getTranslations('LANDING_PAGE.NAVBAR');

  return (
    <header className="navbar">
      <div className="flex items-center gap-8 max-w-6xl mx-auto px-8 h-16">
        <Link href="/" className="flex items-center gap-2.5 no-underline shrink-0">
          <AppLogo />
          <span className="text-lg font-bold text-blue-950 tracking-tight">Travel Booker</span>
        </Link>

        <nav className="flex items-center gap-1 flex-1">
          {navLinks.map((link) => (
            <a key={link.label} className="nav-link" href={link.href}>
              {t(`LINKS.${link.label}`)}
            </a>
          ))}
        </nav>

        <div className="flex items-center gap-3 shrink-0">
          <Link href="/login" className="btn btn--ghost">{t('SIGN_IN')}</Link>
          <Link href="/register" className="btn btn--primary">{t('GET_STARTED')}</Link>
        </div>
      </div>
    </header>
  );
};

export default Navbar;
