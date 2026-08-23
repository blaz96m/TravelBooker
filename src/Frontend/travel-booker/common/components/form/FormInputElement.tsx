import BaseInput from '@/common/components/input/BaseInput';
import FloatingInput from '@/common/components/input/FloatingInput';
import FormElement from '@/common/components/form/FormElement';
import useFormInput from '@/common/hooks/useFormInput';
import '@/common/styling/input.css';
import { FormInputFieldProps } from '@/common/types/form/FormFieldTypes';
import React from 'react';
import { FieldError } from 'react-hook-form';

interface FormInputProps extends FormInputFieldProps {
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
  validationType,
  showErrorOnBlur,
  hideErrorMessage = false,
  hideLabel = false,
  isFloatingLabel = false,
  ...fieldProps
}: FormInputProps) => {
  const resolvedErrorMessage = errors?.message;

  const {
    onFocus,
    onBlur,
    displayErrorMessage,
    displayInputErrorStyling,
  } = useFormInput({
    errorMessage: resolvedErrorMessage,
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
      errorMessage={resolvedErrorMessage}
      isRequired={isRequired}
      displayErrorMessage={displayErrorMessage}
      hideLabel={hideLabel || isFloatingLabel}
    />
  );
};

export default FormInputElement;
