import { FormFieldTypes } from '@/common/enums/formFieldTypes';
import { RadioInputOptions } from '@/common/types/input/RadioInputTypes';

type FieldErrorMessages = {
  [key: string]: string;
};

type BaseFieldConstraints = {
  isRequired: boolean;
  maxLength?: number;
  minLenght?: number;
};

export type FieldValidationType = 'onBlur' | 'onChange' | 'none';

type CustomFieldConstraints = {
  [key: string]:
    | string
    | boolean
    | RegExp
    | number
    | Array<string | number | RegExp>;
};

type FieldConstraints = BaseFieldConstraints & CustomFieldConstraints;

// eslint-disable-next-line @typescript-eslint/no-explicit-any
type ValidatorCallback = (input: any) => boolean;

type FieldValidators = {
  [key: string]: ValidatorCallback;
};

interface BaseFieldConfiguration {
  type: FormFieldTypes;
  label?: string;
  errorMessages?: FieldErrorMessages;
  constraints?: FieldConstraints;
}

export interface InputFieldConfiguration extends BaseFieldConfiguration {
  id: string;
  validationType: FieldValidationType;
  placeholder?: string;
  showErrorOnBlur?: boolean;
  validators?: FieldValidators;
}

export interface RadioGroupInputFieldConfiguration extends BaseFieldConfiguration {
  radioOptions: RadioInputOptions[];
}

export type FiledConfiguration =
  | InputFieldConfiguration
  | RadioGroupInputFieldConfiguration;
