import { accommodations } from '@/features/landing-page/constants/accommodations';
import { getTranslations } from 'next-intl/server';
import { ChevronRight } from 'lucide-react';

const FeaturesSection = async () => {
  const t = await getTranslations('LANDING_PAGE.FEATURES_SECTION');

  return (
    <section className="py-24 bg-white">
      <div className="max-w-6xl mx-auto px-8">
        <div className="mb-14">
          <span className="text-xs font-semibold tracking-widest uppercase text-blue-700 block mb-3">
            {t('EYEBROW')}
          </span>
          <div className="flex items-end justify-between gap-8">
            <h2 className="text-[clamp(1.75rem,3vw,2.75rem)] font-bold text-blue-950 leading-tight m-0">
              {t('HEADING')}
            </h2>
            <p className="text-sm text-gray-500 max-w-xs leading-relaxed shrink-0 max-md:hidden">
              {t('SUBTEXT')}
            </p>
          </div>
        </div>

        <div className="grid grid-cols-3 gap-6 max-md:grid-cols-1">
          {accommodations.map((acc) => (
            <div key={acc.type} className="accommodation-card">
              <div
                className="accommodation-card__image"
                style={{ background: acc.gradient }}
              >
                <span className="accommodation-card__badge">
                  {t(`ACCOMMODATIONS.${acc.type}.TYPE`)}
                </span>
              </div>
              <div className="accommodation-card__content">
                <h3 className="accommodation-card__title">
                  {t(`ACCOMMODATIONS.${acc.type}.TITLE`)}
                </h3>
                <p className="accommodation-card__count">
                  {t(`ACCOMMODATIONS.${acc.type}.COUNT`)}
                </p>
                <p className="accommodation-card__body">
                  {t(`ACCOMMODATIONS.${acc.type}.BODY`)}
                </p>
                <a href="#" className="accommodation-card__link">
                  {t(`ACCOMMODATIONS.${acc.type}.LINK`)}
                  <ChevronRight size={14} />
                </a>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default FeaturesSection;
