import { categories } from '@/features/landing-page/constants/heroCategories';
import { getTranslations } from 'next-intl/server';
import { Search } from 'lucide-react';

const HeroSection = async () => {
  const t = await getTranslations('LANDING_PAGE.HERO_SECTION');

  return (
    <section className="hero">
      <div className="hero__split">
        <div className="hero__left">
          <p className="hero__eyebrow">{t('EYEBROW')}</p>

          <div className="hero__display">
            <span className="hero__display-line">{t('DISPLAY_LINE_1')}</span>
            <span className="hero__display-line">{t('DISPLAY_LINE_2')}</span>
            <span className="hero__display-line hero__display-line--accent">{t('DISPLAY_LINE_3')}</span>
          </div>

          <div className="hero__search-bar flex">
            <div className="hero__search-field flex-[2]">
              <span className="hero__search-label">{t('SEARCH.DESTINATION_LABEL')}</span>
              <input
                className="hero__search-input"
                type="text"
                placeholder={t('SEARCH.DESTINATION_PLACEHOLDER')}
              />
            </div>
            <div className="hero__search-field flex-1">
              <span className="hero__search-label">{t('SEARCH.CHECK_IN_LABEL')}</span>
              <input className="hero__search-input" type="date" />
            </div>
            <div className="hero__search-field flex-1">
              <span className="hero__search-label">{t('SEARCH.CHECK_OUT_LABEL')}</span>
              <input className="hero__search-input" type="date" />
            </div>
            <button type="button" className="hero__search-btn">
              <Search size={17} />
              {t('SEARCH.BUTTON')}
            </button>
          </div>

          <p className="text-sm text-gray-400">
            {t.rich('STATS', {
              bold: (chunks) => (
                <strong className="text-blue-950 font-semibold">{chunks}</strong>
              ),
            })}
          </p>
        </div>

        <div className="hero__mosaic">
          <div className="hero__mosaic-cell hero__mosaic-cell--1">
            <span className="hero__mosaic-label">{t('MOSAIC.SANTORINI')}</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--2">
            <span className="hero__mosaic-label">{t('MOSAIC.AMALFI_COAST')}</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--3">
            <span className="hero__mosaic-label">{t('MOSAIC.BALI')}</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--4">
            <span className="hero__mosaic-label">{t('MOSAIC.DUBROVNIK')}</span>
          </div>
        </div>
      </div>

      <div className="hero__categories">
        {categories.map((cat) => (
          <a key={cat.label} href="#" className="category-tile">
            <span className="category-tile__icon">
              <cat.icon size={22} />
            </span>
            <span className="category-tile__count">{t(`CATEGORIES.${cat.label}.COUNT`)}</span>
            <span className="category-tile__label">{t(`CATEGORIES.${cat.label}.LABEL`)}</span>
          </a>
        ))}
      </div>
    </section>
  );
};

export default HeroSection;
