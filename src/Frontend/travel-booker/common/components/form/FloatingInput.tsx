import FloatingInputLabel from '@/common/components/form/FloatingInputLabel';
import InputErrorMessage from '@/common/components/form/InputErrorMessage';
import '@/common/styling/input.css';
import cn from '@/common/utils/cn';
import React from 'react';

interface FloatingInputProps extends React.ComponentPropsWithoutRef<'input'> {
  id: string;
  label: string;
  hasError: boolean;
  type?: string;
  placeholder?: string;
  autoComplete?: string;
  isRequired?: boolean;
  hideLabel?: boolean;
}

const FloatingInput = ({
  id,
  label,
  type = 'text',
  placeholder,
  autoComplete,
  isRequired,
  hideLabel = false,
  hasError = false,
  ...rest
}: FloatingInputProps) => {
  return (
    <div className="input-container">
      <div className="input-wrapper input-wrapper--floating">
        <input
          id={id}
          type={type}
          className={cn('input', hasError && 'input--error')}
          placeholder={placeholder ?? ' '}
          autoComplete={autoComplete}
          {...rest}
        />
        {!hideLabel && (
          <FloatingInputLabel
            fieldId={id}
            label={label}
            isRequired={isRequired}
          />
        )}
      </div>
    </div>
  );
};

export default FloatingInput;
