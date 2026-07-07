import {
  BaseFormHookParams,
  FormValidationType,
  BaseFormHookReturn,
} from '@/common/types/FormHook';
import handleFieldPropsRegistration from '@/infrastructure/utils/form/handleFieldPropsRegistration';
import { FieldValues, useForm } from 'react-hook-form';

const useBaseForm = <TFieldValues extends FieldValues>({
  fieldsConfig,
  formProps,
  fieldsDisabled,
}: BaseFormHookParams<TFieldValues>): BaseFormHookReturn<TFieldValues> => {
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
  );

  return { formData, fieldProps };
};

export default useBaseForm;
