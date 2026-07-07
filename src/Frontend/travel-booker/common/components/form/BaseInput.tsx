import '@/common/styling/input.css';
import cn from '@/common/utils/cn';
import React from 'react';

interface FormInputProps extends React.ComponentPropsWithoutRef<'input'> {
  id: string;
  type: string;
  hasError: boolean;
}

const BaseInput = ({
  id,
  type = 'text',
  hasError,
  ...rest
}: FormInputProps) => {
  const className = cn('input', hasError && 'input--error');
  return (
    <input id={id} type={type} className={className} {...rest} />
  );
};

export default BaseInput;
