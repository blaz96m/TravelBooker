import '@/common/styling/input.css';
import { ComponentPropsWithRef } from 'react';

interface RadioInputProps extends ComponentPropsWithRef<'input'> {
  label: string;
  value: string;
}

const RadioInput = ({
  label,
  value,
  id,
  ...otherProps
}: RadioInputProps) => {
  return (
    <div className="radio-switch-option">
      <input
        type="radio"
        id={id}
        value={value}
        className="radio-switch-input"
        {...otherProps}
      />
      <label htmlFor={id} className="radio-switch-label">
        {label}
      </label>
    </div>
  );
};

export default RadioInput;
