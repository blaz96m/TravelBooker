import {
  FieldConfiguration,
  FieldValidationType,
} from '@/common/types/formConfiguration';
import {
  FieldValues,
  SubmitHandler,
  UseFormProps,
  UseFormReturn,
} from 'react-hook-form';

type FormSubmitAction<TFieldValues> = SubmitHandler<TFieldValues>;

export interface FormHookParams<TFieldValues extends FieldValues> {
  onSubmit: FormSubmitAction<TFieldValues>;
  isSubmitDisabled?: boolean;
  fieldsDisabled?: boolean;
}

export type FormFieldsConfiguration<TFieldValues> = {
  [k in keyof TFieldValues]: FieldConfiguration;
};

export type FieldProps = React.ComponentPropsWithRef<'input'> & {
  id: string;
  validationType: FieldValidationType;
  isRequired?: boolean;
  label?: string;
  showErrorOnBlur?: boolean;
};

export type ResolvedFieldProps<TFieldValues> = {
  [k in keyof TFieldValues]: FieldProps;
};

export type FormValidationType =
  | 'onSubmit'
  | 'onBlur'
  | 'onChange'
  | 'onTouched'
  | 'all'
  | undefined;

export interface BaseFormHookParams<
  TFieldValues extends FieldValues,
> {
  fieldsConfig: FormFieldsConfiguration<TFieldValues>;
  formProps: UseFormProps<TFieldValues>;
  onSubmit: FormSubmitAction<TFieldValues>;
  isSubmitDisabled?: boolean;
  fieldsDisabled?: boolean;
}

export type BaseFormHookReturn<TFieldValues extends FieldValues> = {
  formData: UseFormReturn<TFieldValues>;
  fieldProps: ResolvedFieldProps<TFieldValues>;
  handleFormSubmit: React.FormEventHandler<HTMLFormElement>;
};

export type BaseFromHook<TFieldValues extends FieldValues> = (
  params: BaseFormHookParams<TFieldValues>,
) => BaseFormHookReturn<TFieldValues>;

export type FormHook<TForm, TFieldValues extends FieldValues> = (
  params: FormHookParams<TFieldValues>,
) => TForm;

export default BaseFromHook;
