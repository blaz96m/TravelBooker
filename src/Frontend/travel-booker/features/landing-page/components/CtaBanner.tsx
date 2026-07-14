import Link from 'next/link';
import {
  Perk,
  listerPerks,
  renterPerks,
} from '@/features/landing-page/constants/accountPerks';
import {
  Step,
  listerSteps,
  renterSteps,
} from '@/features/landing-page/constants/setupSteps';
import { getTranslations } from 'next-intl/server';
import { Check } from 'lucide-react';

type StepListProps = { steps: Step[]; namespace: 'RENTER' | 'LISTER' };
type PerkListProps = { perks: Perk[]; panel: 'RENTER_PANEL' | 'LISTER_PANEL' };

const StepList = async ({ steps, namespace }: StepListProps) => {
  const t = await getTranslations('LANDING_PAGE.SETUP_STEPS');

  return (
    <ol className="how-steps">
      {steps.map((step, i) => (
        <li key={step.number} className="how-step">
          <div className="how-step__track">
            <div className="how-step__number">{step.number}</div>
            {i < steps.length - 1 && (
              <div className="how-step__connector" />
            )}
          </div>
          <div className="how-step__content">
            <h3 className="how-step__title">{t(`${namespace}.STEP_${step.number}.TITLE`)}</h3>
            <p className="how-step__body">{t(`${namespace}.STEP_${step.number}.DESCRIPTION`)}</p>
          </div>
        </li>
      ))}
    </ol>
  );
};

const PerkList = async ({ perks, panel }: PerkListProps) => {
  const t = await getTranslations('LANDING_PAGE.CTA_BANNER');

  return (
    <ul className="accounts-panel__perks">
      {perks.map((perk) => (
        <li key={perk.label} className="accounts-panel__perk">
          <span className="accounts-panel__perk-icon">
            <Check className="text-success-base" height={12} width={12} />
          </span>
          {t(`${panel}.PERKS.${perk.label}`)}
          {perk.soon && (
            <span className="accounts-panel__perk-tag">{t('SOON_TAG')}</span>
          )}
        </li>
      ))}
    </ul>
  );
};

const AccountTypesSection = async () => {
  const t = await getTranslations('LANDING_PAGE.CTA_BANNER');

  return (
    <section>
      <div className="py-16 bg-slate-50 text-center">
        <span className="text-xs font-semibold tracking-widest uppercase text-primary block mb-3">
          {t('EYEBROW')}
        </span>
        <h2 className="text-[clamp(1.75rem,3vw,2.75rem)] font-bold text-navy leading-tight mb-4">
          {t('HEADING')}
        </h2>
        <p className="text-base text-muted max-w-lg mx-auto leading-relaxed">
          {t('SUBTEXT')}
        </p>
      </div>
      <div className="accounts-split">
        <div className="accounts-panel accounts-panel--light">
          <h2 className="accounts-panel__role-heading">
            {t('RENTER_PANEL.HEADING')}
          </h2>
          <StepList steps={renterSteps} namespace="RENTER" />
          <hr className="accounts-panel__divider" />
          <p className="accounts-panel__body">
            {t('RENTER_PANEL.BODY')}
          </p>
          <PerkList perks={renterPerks} panel="RENTER_PANEL" />
          <div className="accounts-panel__actions">
            <Link href="/register" className="btn btn--primary">
              {t('RENTER_PANEL.ACTIONS.CREATE_ACCOUNT')}
            </Link>
            <Link href="/" className="btn btn--text">
              {t('RENTER_PANEL.ACTIONS.BROWSE_GUEST')} &rarr;
            </Link>
          </div>
        </div>

        <div className="accounts-panel accounts-panel--dark">
          <h2 className="accounts-panel__role-heading">
            {t('LISTER_PANEL.HEADING')}
          </h2>
          <StepList steps={listerSteps} namespace="LISTER" />
          <hr className="accounts-panel__divider accounts-panel__divider--dark" />
          <p className="accounts-panel__body">
            {t('LISTER_PANEL.BODY')}
          </p>
          <PerkList perks={listerPerks} panel="LISTER_PANEL" />
          <div className="accounts-panel__actions">
            <Link href="/register" className="btn btn--white btn--lg">
              {t('LISTER_PANEL.ACTIONS.CREATE_ACCOUNT')}
            </Link>
          </div>
        </div>
      </div>
    </section>
  );
};

export default AccountTypesSection;
