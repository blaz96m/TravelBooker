import BaseInput from '@/common/components/form/BaseInput';
import FloatingInput from '@/common/components/form/FloatingInput';
import FormElement from '@/common/components/form/FormElement';
import useFormInput from '@/common/hooks/useFormInput';
import '@/common/styling/input.css';
import { FieldProps } from '@/common/types/FormHook';
import React from 'react';
import { FieldError } from 'react-hook-form';

interface FormInputProps extends FieldProps {
  type: string;
  errors?: FieldError;
  hideErrorMessage?: boolean;
  hideLabel?: boolean;
  isFloatingLabel?: boolean;
  labelElement?: React.ReactNode;
}

// Use with react hook form
const FormInputElement = ({
  errors,
  label,
  isRequired,
  hideErrorMessage = false,
  hideLabel = false,
  isFloatingLabel = false,
  validationType,
  showErrorOnBlur,
  ...fieldProps
}: FormInputProps) => {
  const errorMessage = errors?.message;

  const {
    onFocus,
    onBlur,
    displayErrorMessage,
    displayInputErrorStyling,
  } = useFormInput({
    errorMessage,
    hideErrorMessage,
    defaultOnBlur: fieldProps.onBlur,
    defaultOnFocus: fieldProps.onFocus,
    validationType,
    showErrorOnBlur,
  });

  const inputComponentProps = {
    ...fieldProps,
    onFocus,
    onBlur,
    hasError: displayInputErrorStyling,
    label,
  };

  const InputComponent =
    isFloatingLabel && label ? (
      <FloatingInput
        {...inputComponentProps}
        label={inputComponentProps.label!}
        hideLabel={hideLabel}
      />
    ) : (
      <BaseInput
        {...inputComponentProps}
        hasError={displayInputErrorStyling}
      />
    );

  return (
    <FormElement
      component={InputComponent}
      fieldId={fieldProps.id}
      label={label}
      errorMessage={errorMessage}
      isRequired={isRequired}
      displayErrorMessage={displayErrorMessage}
      hideLabel={hideLabel || isFloatingLabel}
    />
  );
};

export default FormInputElement;
