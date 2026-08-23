import cn from '@/common/utils/cn';
import PASSWORD_REQUIREMENTS from '@/features/authentication/constants/passwordRequirements';
import { useUserRegistrationState } from '@/features/authentication/context/UserRegistrationContext';
import { isNil, includes, size } from 'lodash-es';
import { Check } from 'lucide-react';
import { useTranslations } from 'next-intl';

type PasswordRequirementStepProps = {
  step: {
    id: string;
    label: string;
  };
  index: number;
};

const PasswordRequirementsStep = ({
  step,
  index,
}: PasswordRequirementStepProps) => {
  const t = useTranslations();
  const { id, label } = step;
  const { passwordErrorMessages } = useUserRegistrationState();
  const isValid =
    !isNil(passwordErrorMessages) &&
    !includes(passwordErrorMessages, t(id));

  const currentStep = index + 1;

  const isNotLastRequirment =
    currentStep < size(PASSWORD_REQUIREMENTS);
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
            <span>{currentStep}</span>
          )}
        </div>
        {isNotLastRequirment && (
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
          {t(label)}
        </span>
      </div>
    </div>
  );
};

export default PasswordRequirementsStep;
