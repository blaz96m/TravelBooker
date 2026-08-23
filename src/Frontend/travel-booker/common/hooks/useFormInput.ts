import { useState, FocusEvent } from 'react';
import { isEmpty, isFunction } from 'lodash-es';
import { FieldValidationType } from '@/common/types/form/FormConfigurationTypes';

type UseFormInputReturn = {
  onFocus: (e: FocusEvent<HTMLInputElement>) => void;
  onBlur: (e: FocusEvent<HTMLInputElement>) => void;
  displayInputErrorStyling: boolean;
  displayErrorMessage: boolean;
};

type UseFormInputProps = {
  validationType: FieldValidationType;
  defaultOnBlur?: (e: FocusEvent<HTMLInputElement>) => void;
  defaultOnFocus?: (e: FocusEvent<HTMLInputElement>) => void;
  errorMessage?: string;
  hideErrorMessage?: boolean;
  showErrorOnBlur?: boolean;
};

const useFormInput = ({
  defaultOnBlur,
  defaultOnFocus,
  validationType,
  errorMessage,
  hideErrorMessage,
  showErrorOnBlur,
}: UseFormInputProps): UseFormInputReturn => {
  const [displayErrorDetails, setDisplayErrorDetails] =
    useState(true);

  const onFocus = (e: FocusEvent<HTMLInputElement>) => {
    if (isFunction(defaultOnFocus)) {
      defaultOnFocus(e);
    }
    if (validationType === 'onBlur' || showErrorOnBlur) {
      setDisplayErrorDetails(false);
    }
  };

  const onBlur = (e: FocusEvent<HTMLInputElement>) => {
    if (isFunction(defaultOnBlur)) {
      defaultOnBlur(e);
    }
    if (validationType === 'onBlur' || showErrorOnBlur) {
      setDisplayErrorDetails(true);
    }
  };

  const hasError = !isEmpty(errorMessage);

  const displayInputErrorStyling = hasError && displayErrorDetails;
  const displayErrorMessage =
    hasError && !hideErrorMessage && displayErrorDetails;

  return {
    onFocus,
    onBlur,
    displayInputErrorStyling,
    displayErrorMessage,
  };
};

export default useFormInput;
