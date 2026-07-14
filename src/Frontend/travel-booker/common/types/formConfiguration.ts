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

type FieldProps = {
  id: string;
  label?: string;
  placeholder?: string;
};

type FieldValidators = {
  [key: string]: ValidatorCallback;
};

export type FieldConfiguration = {
  fieldProps: FieldProps;
  validationType: FieldValidationType;
  showErrorOnBlur?: boolean;
  label?: string;
  placeholder?: string;
  errorMessages?: FieldErrorMessages;
  constraints?: FieldConstraints;
  validators?: FieldValidators;
};
