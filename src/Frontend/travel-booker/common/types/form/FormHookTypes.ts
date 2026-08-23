import { FormInputFieldProps } from '@/common/types/form/FormFieldTypes';
import { FiledConfiguration } from '@/common/types/form/FormConfigurationTypes';
import { FormRadioInputGroupFieldProps } from '@/common/types/form/FormFieldTypes';
import {
  FieldErrors,
  FieldValues,
  SubmitHandler,
  UseFormProps,
  UseFormReturn,
} from 'react-hook-form';

type FormSubmitAction<TFieldValues> = SubmitHandler<TFieldValues>;

export interface FormHookParams<TFieldValues extends FieldValues> {
  onSubmit: FormSubmitAction<TFieldValues>;
  isSubmitPending?: boolean;
  fieldsDisabled?: boolean;
}

export type FormFieldsConfiguration<TFieldValues> = {
  [k in keyof TFieldValues]: FiledConfiguration;
};

type FormFieldProps =
  | FormInputFieldProps
  | FormRadioInputGroupFieldProps;

export type ResolvedFieldProps<TFieldValues> = {
  [k in keyof TFieldValues]: FormFieldProps;
};

type FormProps = {
  handleFormSubmit: React.FormEventHandler<HTMLFormElement>;
  isValid: boolean;
  isSubmitDisabled?: boolean;
};

export interface BaseForm<
  TFieldProps,
  TFormValues extends FieldValues = Record<string, string>,
> {
  errors: FieldErrors<TFormValues>;
  fieldProps: TFieldProps;
  formProps: FormProps;
}

export type FormValidationType =
  | 'onSubmit'
  | 'onBlur'
  | 'onChange'
  | 'onTouched'
  | 'all'
  | undefined;

export type FieldActions<TFieldValues> = {
  [k in keyof TFieldValues]?: {
    onChange?: (e?: React.ChangeEvent<HTMLInputElement>) => void;
    onFocus?: (e?: React.FocusEvent<HTMLInputElement>) => void;
    onBlur?: (e?: React.FocusEvent<HTMLInputElement>) => void;
    onKeyDown?: (e?: React.KeyboardEvent<HTMLInputElement>) => void;
    onKeyUp?: (e?: React.KeyboardEvent<HTMLInputElement>) => void;
  };
};

export interface BaseFormHookParams<
  TFieldValues extends FieldValues,
> {
  fieldsConfig: FormFieldsConfiguration<TFieldValues>;
  formProps: UseFormProps<TFieldValues>;
  onSubmit: FormSubmitAction<TFieldValues>;
  fieldActions?: FieldActions<TFieldValues>;
  isSubmitPending?: boolean;
  fieldsDisabled?: boolean;
}

export type BaseFormHookReturn<
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
> = {
  formData: UseFormReturn<TFieldValues>;
  fieldProps: TFieldProps;
  isSubmitDisabled?: boolean;
  handleFormSubmit: React.FormEventHandler<HTMLFormElement>;
};

export type BaseFromHook<TFieldValues extends FieldValues> = (
  params: BaseFormHookParams<TFieldValues>,
) => BaseFormHookReturn<
  TFieldValues,
  ResolvedFieldProps<TFieldValues>
>;

export type FormHook<TForm, TFieldValues extends FieldValues> = (
  params: FormHookParams<TFieldValues>,
) => TForm;

export default BaseFromHook;
