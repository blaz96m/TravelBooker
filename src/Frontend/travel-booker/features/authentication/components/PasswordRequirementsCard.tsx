'use client';
import ProgressBar from '@/common/components/ProgressBar';
import cn from '@/common/utils/cn';
import { Check } from 'lucide-react';
import { includes, isArray, isNil, map, size } from 'lodash-es';
import { useTranslations } from 'next-intl';
import { useUserRegistrationState } from '@/features/authentication/context/UserRegistrationContext';

const PasswordRequirementsCard = () => {
  const t = useTranslations('AUTH.REGISTER');

  const requirements = [
    {
      id: t('FORM.PASSWORD.ERRORS.TOO_SHORT'),
      label: t('PASSWORD_REQUIREMENTS.MIN_LENGTH'),
    },
    {
      id: t('FORM.PASSWORD.ERRORS.MISSING_UPPERCASE'),
      label: t('PASSWORD_REQUIREMENTS.UPPERCASE'),
    },
    {
      id: t('FORM.PASSWORD.ERRORS.MISSING_NUMBER'),
      label: t('PASSWORD_REQUIREMENTS.NUMBER'),
    },
    {
      id: t('FORM.PASSWORD.ERRORS.MISSING_SPECIAL'),
      label: t('PASSWORD_REQUIREMENTS.SPECIAL'),
    },
  ];

  const { passwordErrorMessages, isPasswordStrengthSectionVisible } =
    useUserRegistrationState();

  const calculateProgress = (): number => {
    if (isNil(passwordErrorMessages)) return 0;
    const errorCount = isArray(passwordErrorMessages)
      ? size(passwordErrorMessages)
      : 1;
    return (
      100 * ((size(requirements) - errorCount) / size(requirements))
    );
  };

  return (
    <div
      className={cn(
        'pw-requirements',
        isPasswordStrengthSectionVisible &&
          'pw-requirements--visible',
      )}
    >
      <p className="pw-requirements__title">
        {t('PASSWORD_REQUIREMENTS.TITLE')}
      </p>
      <ProgressBar
        heightInPx={4}
        percentCompleted={calculateProgress}
        containerClassName="pw-requirements__bar"
      />
      <div className="pw-steps">
        {map(requirements, ({ id, label }, index) => {
          const isValid =
            !isNil(passwordErrorMessages) &&
            !includes(passwordErrorMessages, id);
          return (
            <div key={id} className="pw-step">
              <div className="pw-step__track">
                <div
                  className={cn(
                    'pw-step__indicator',
                    isValid && 'pw-step__indicator--valid',
                  )}
                >
                  {isValid ? (
                    <Check size={13} strokeWidth={3} />
                  ) : (
                    <span>{index + 1}</span>
                  )}
                </div>
                {index < size(requirements) - 1 && (
                  <div className="pw-step__connector" />
                )}
              </div>
              <div className="pw-step__content">
                <span
                  className={cn(
                    'pw-step__label',
                    isValid && 'pw-step__label--valid',
                  )}
                >
                  {label}
                </span>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};

export default PasswordRequirementsCard;
