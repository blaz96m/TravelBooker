'use client';
import ProgressBar from '@/common/components/ProgressBar';
import cn from '@/common/utils/cn';
import { Check } from 'lucide-react';
import { includes, isArray, isNil, map, size } from 'lodash-es';
import { useTranslations } from 'next-intl';
import { useUserRegistrationState } from '@/features/authentication/context/UserRegistrationContext';
import PASSWORD_REQUIREMENTS from '@/features/authentication/constants/passwordRequirements';
import PasswordRequirementsStep from '@/features/authentication/components/PasswordRequirementStep';

const PasswordRequirementsCard = () => {
  const t = useTranslations('AUTH.REGISTER');

  const { passwordErrorMessages, isPasswordStrengthSectionVisible } =
    useUserRegistrationState();

  const calculateProgress = (): number => {
    if (isNil(passwordErrorMessages)) return 0;
    const errorCount = isArray(passwordErrorMessages)
      ? size(passwordErrorMessages)
      : 1;
    return (
      100 *
      ((size(PASSWORD_REQUIREMENTS) - errorCount) /
        size(PASSWORD_REQUIREMENTS))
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
        {map(PASSWORD_REQUIREMENTS, (step, index) => {
          return (
            <PasswordRequirementsStep
              key={step.id}
              step={step}
              index={index}
            />
          );
        })}
      </div>
    </div>
  );
};

export default PasswordRequirementsCard;
