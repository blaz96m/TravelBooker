'use client';
import {
  BaseFormHookParams,
  FormValidationType,
  BaseFormHookReturn,
} from '@/common/types/FormHook';
import handleFieldPropsRegistration from '@/infrastructure/utils/form/handleFieldPropsRegistration';
import { useTranslations } from 'next-intl';
import { FieldValues, useForm } from 'react-hook-form';

const useBaseForm = <TFieldValues extends FieldValues>({
  fieldsConfig,
  formProps,
  fieldsDisabled,
  onSubmit,
}: BaseFormHookParams<TFieldValues>): BaseFormHookReturn<TFieldValues> => {
  const t = useTranslations();

  const formValidationType: FormValidationType =
    formProps.mode || 'onBlur';

  const formData = useForm<TFieldValues>(formProps);

  const { trigger, register } = formData;

  const fieldProps = handleFieldPropsRegistration(
    fieldsConfig,
    trigger,
    register,
    formValidationType,
    fieldsDisabled,
    t,
  );

  const { handleSubmit } = formData;

  return {
    formData,
    fieldProps,
    handleFormSubmit: handleSubmit(onSubmit),
  };
};

export default useBaseForm;
