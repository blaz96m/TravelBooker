import { FieldError } from 'react-hook-form';
import { FieldValidationType } from '@/common/types/form/FormConfigurationTypes';
import { RadioInputOptions } from '@/common/types/input/RadioInputTypes';

export type FormInputFieldProps =
  React.ComponentPropsWithRef<'input'> & {
    id: string;
    validationType: FieldValidationType;
    isRequired?: boolean;
    label?: string;
    showErrorOnBlur?: boolean;
  };

export interface FormRadioInputGroupFieldProps extends React.ComponentPropsWithRef<'input'> {
  radioOptions: RadioInputOptions[];
  isRequired?: boolean;
  label?: string;
}

export interface FormFieldComponentProps extends FormInputFieldProps {
  errors?: FieldError;
  hideErrorMessage?: boolean;
  hideLabel?: boolean;
  labelElement?: React.ReactNode;
}

export interface FormRadioGroupFieldComponentProps extends FormRadioInputGroupFieldProps {
  errors?: FieldError;
  hideErrorMessage?: boolean;
  hideLabel?: boolean;
  labelElement?: React.ReactNode;
}
