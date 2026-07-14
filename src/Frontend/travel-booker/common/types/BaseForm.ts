import { ResolvedFieldProps } from '@/common/types/FormHook';
import { FieldErrors, FieldValues } from 'react-hook-form';

interface BaseForm<
  TFormValues extends FieldValues = Record<string, string>,
> {
  errors: FieldErrors<TFormValues>;
  fieldProps: ResolvedFieldProps<TFormValues>;
  handleFormSubmit: React.FormEventHandler<HTMLFormElement>;
  isValid: boolean;
}

export default BaseForm;
