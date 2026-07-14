import AppLogo from '@/common/components/AppLogo';
import {
  footerSections,
  socialLinks,
} from '@/features/landing-page/constants/footerLinks';
import { getTranslations } from 'next-intl/server';
import Link from 'next/link';

const Footer = async () => {
  const t = await getTranslations('LANDING_PAGE.FOOTER');

  return (
    <footer className="footer text-white/65">
      <div className="max-w-6xl mx-auto px-8 pt-16 pb-8">
        <div className="grid grid-cols-[2fr_1fr_1fr_1fr] gap-12 max-lg:grid-cols-2 max-md:grid-cols-1">
          <div>
            <Link href="/" className="flex items-center gap-2.5 no-underline mb-4">
              <AppLogo />
              <span className="text-lg font-bold text-white">Travel Booker</span>
            </Link>
            <p className="text-sm leading-relaxed max-w-xs m-0">
              {t('DESCRIPTION')}
            </p>
          </div>

          {footerSections.map((section) => (
            <div key={section.heading}>
              <h4 className="text-xs font-semibold tracking-widest uppercase text-white mb-5">
                {t(`${section.heading}.HEADING`)}
              </h4>
              <div className="flex flex-col gap-3">
                {section.links.map((link) => (
                  <a key={link.label} className="footer__link" href={link.href}>
                    {t(`${section.heading}.${link.label}`)}
                  </a>
                ))}
              </div>
            </div>
          ))}

          <div>
            <h4 className="text-xs font-semibold tracking-widest uppercase text-white mb-5">
              {t('FOLLOW_US.HEADING')}
            </h4>
            <div className="flex flex-col gap-3">
              {socialLinks.map((social) => (
                <a key={social.label} className="footer__link" href={social.href}>
                  {t(`FOLLOW_US.${social.label}`)}
                </a>
              ))}
            </div>
          </div>
        </div>

        <div className="flex items-center justify-between mt-10 pt-6 border-t border-white/10 text-sm max-md:flex-col max-md:gap-4 max-md:text-center">
          <p className="m-0">
            {t('COPYRIGHT', { year: new Date().getFullYear() })}
          </p>
          <div className="flex gap-6">
            <a className="footer__link text-sm" href="#">{t('LEGAL.PRIVACY')}</a>
            <a className="footer__link text-sm" href="#">{t('LEGAL.TERMS')}</a>
            <a className="footer__link text-sm" href="#">{t('LEGAL.COOKIES')}</a>
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
