'use client';
import ProgressBar from '@/common/components/ProgressBar';
import cn from '@/common/utils/cn';
import { useRegistrationState } from '@/features/authentication/context/RegistrationContext';
import registrationFormConfig from '@/features/authentication/forms/config/registrationFormConfig';
import { Check } from 'lucide-react';
import { includes, isArray, isNil, map, size } from 'lodash-es';

const errorMessages = registrationFormConfig.password.errorMessages;

const requirements = [
  { id: errorMessages.tooShort, label: 'At least 6 characters' },
  {
    id: errorMessages.missingUpperCaseChar,
    label: 'One uppercase letter',
  },
  { id: errorMessages.missingNumber, label: 'One number' },
  {
    id: errorMessages.missingSpecialChar,
    label: 'One special character',
  },
];

const PasswordRequirementsCard = () => {
  const { passwordErrorMessages, isPasswordStrengthSectionVisible } =
    useRegistrationState();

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
      <p className="pw-requirements__title">Password strength</p>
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
