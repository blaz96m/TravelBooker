import { BaseForm } from '@/common/types/form/FormHookTypes';
import { FormInputFieldProps } from '@/common/types/form/FormFieldTypes';
import { FormHook } from '@/common/types/form/FormHookTypes';
import userLoginFormConfig from '@/features/authentication/forms/config/userLoginFormConfig';
import createUserLoginFormSchema, {
  UserLoginFormValues,
} from '@/features/authentication/forms/schemas/userLoginFormSchema';
import useBaseForm from '@/infrastructure/hooks/useBaseForm';
import { zodResolver } from '@hookform/resolvers/zod';
import { useTranslations } from 'next-intl';

type UserLoginFormFieldProps = {
  email: FormInputFieldProps;
  password: FormInputFieldProps;
};

type UserLoginForm = BaseForm<
  UserLoginFormFieldProps,
  UserLoginFormValues
>;

const useUserLoginForm: FormHook<
  UserLoginForm,
  UserLoginFormValues
> = ({ onSubmit, fieldsDisabled, isSubmitPending }) => {
  const t = useTranslations();

  const schema = createUserLoginFormSchema(t);

  const { fieldProps, formData, handleFormSubmit, isSubmitDisabled } =
    useBaseForm<UserLoginFormValues, UserLoginFormFieldProps>({
      fieldsConfig: userLoginFormConfig,
      fieldsDisabled,
      isSubmitPending,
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
    formProps: {
      isValid,
      handleFormSubmit,
      isSubmitDisabled,
    },
  };
};

export default useUserLoginForm;
