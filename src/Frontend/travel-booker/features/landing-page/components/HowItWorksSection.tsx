import {
  Step,
  listerSteps,
  renterSteps,
} from '@/features/landing-page/constants/setupSteps';
import { getTranslations } from 'next-intl/server';

type StepListProps = { steps: Step[]; namespace: 'RENTER' | 'LISTER' };

const StepList = async ({ steps, namespace }: StepListProps) => {
  const t = await getTranslations('LANDING_PAGE.SETUP_STEPS');

  return (
    <ol className="how-steps">
      {steps.map((step, i) => (
        <li key={step.number} className="how-step">
          <div className="how-step__track">
            <div className="how-step__number">{step.number}</div>
            {i < steps.length - 1 && <div className="how-step__connector" />}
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

const HowItWorksSection = async () => {
  const t = await getTranslations('LANDING_PAGE.HOW_IT_WORKS_SECTION');

  return (
    <section id="how-it-works" className="py-24 bg-slate-50">
      <div className="max-w-6xl mx-auto px-8">
        <div className="how-it-works-split">
          <div className="how-it-works-panel">
            <h2 className="how-it-works-panel__heading">{t('RENTERS_HEADING')}</h2>
            <StepList steps={renterSteps} namespace="RENTER" />
          </div>
          <div className="how-it-works-panel">
            <h2 className="how-it-works-panel__heading">{t('LISTERS_HEADING')}</h2>
            <StepList steps={listerSteps} namespace="LISTER" />
          </div>
        </div>
      </div>
    </section>
  );
};

export default HowItWorksSection;
