'use client';
import {
  BaseFormHookParams,
  FormValidationType,
  BaseFormHookReturn,
  ResolvedFieldProps,
} from '@/common/types/form/FormHookTypes';
import handleFieldPropsRegistration from '@/infrastructure/utils/form/handleFieldPropsRegistration';
import { useTranslations } from 'next-intl';
import { FieldValues, useForm } from 'react-hook-form';

const useBaseForm = <
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
>({
  fieldsConfig,
  formProps,
  fieldsDisabled,
  isSubmitPending,
  onSubmit,
  fieldActions,
}: BaseFormHookParams<TFieldValues>): BaseFormHookReturn<
  TFieldValues,
  TFieldProps
> => {
  const t = useTranslations();

  const formValidationType: FormValidationType =
    formProps.mode || 'onBlur';

  const formData = useForm<TFieldValues>(formProps);

  const { trigger, register } = formData;

  const fieldProps = handleFieldPropsRegistration<
    TFieldValues,
    TFieldProps
  >(
    fieldsConfig,
    trigger,
    register,
    formValidationType,
    t,
    fieldsDisabled,
    fieldActions,
  );

  const {
    handleSubmit,
    formState: { isValid },
  } = formData;

  return {
    formData,
    fieldProps,
    handleFormSubmit: handleSubmit(onSubmit),
    isSubmitDisabled: !isValid || isSubmitPending,
  };
};

export default useBaseForm;
