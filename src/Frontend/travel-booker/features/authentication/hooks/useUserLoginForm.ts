import BaseForm from '@/common/types/BaseForm';
import { FormHook } from '@/common/types/FormHook';
import userLoginFormConfig from '@/features/authentication/forms/config/userLoginFormConfig';
import createUserLoginFormSchema, {
  UserLoginFormValues,
} from '@/features/authentication/forms/schemas/userLoginFormSchema';
import useBaseForm from '@/infrastructure/hooks/useBaseForm';
import { zodResolver } from '@hookform/resolvers/zod';
import { useTranslations } from 'next-intl';

type UserLoginForm = BaseForm<UserLoginFormValues>;

const useUserLoginForm: FormHook<
  UserLoginForm,
  UserLoginFormValues
> = ({ onSubmit, fieldsDisabled, isSubmitDisabled }) => {
  const t = useTranslations();

  const schema = createUserLoginFormSchema(t);

  const { fieldProps, formData, handleFormSubmit } =
    useBaseForm<UserLoginFormValues>({
      fieldsConfig: userLoginFormConfig,
      fieldsDisabled,
      isSubmitDisabled,
      formProps: {
        criteriaMode: 'all',
        mode: 'onBlur',
        resolver: zodResolver(schema),
      },
      onSubmit,
    });

  const {
    formState: { errors, isValid },
  } = formData;

  return {
    fieldProps,
    handleFormSubmit,
    errors,
    isValid,
  };
};

export default useUserLoginForm;
