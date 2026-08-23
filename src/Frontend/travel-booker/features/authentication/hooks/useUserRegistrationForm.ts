import { zodResolver } from '@hookform/resolvers/zod';
import createUserRegistrationFormSchema, {
  RegistrationFormValues,
} from '@/features/authentication/forms/schemas/userRegistrationFormSchema';
import { useEffect, useRef } from 'react';
import {
  BaseForm,
  FieldActions,
} from '@/common/types/form/FormHookTypes';
import { FormHook } from '@/common/types/form/FormHookTypes';
import {
  FormInputFieldProps,
  FormRadioInputGroupFieldProps,
} from '@/common/types/form/FormFieldTypes';
import useBaseForm from '@/infrastructure/hooks/useBaseForm';
import { userRegistrationFormConfig } from '@/features/authentication/forms/config/userRegistrationFormConfig';
import { useTranslations } from 'next-intl';
import { useUserRegistrationActions } from '@/features/authentication/context/UserRegistrationContext';

type RegistrationFormFieldProps = {
  role: FormRadioInputGroupFieldProps;
  email: FormInputFieldProps;
  password: FormInputFieldProps;
  confirmPassword: FormInputFieldProps;
};

type RegistrationForm = BaseForm<
  RegistrationFormFieldProps,
  RegistrationFormValues
>;
const useUserRegistrationForm: FormHook<
  RegistrationForm,
  RegistrationFormValues
> = ({ onSubmit, fieldsDisabled, isSubmitPending }) => {
  const t = useTranslations();

  const {
    showPasswordStrength,
    hidePasswordStrength,
    updatePasswordErrors,
  } = useUserRegistrationActions();

  const schema = createUserRegistrationFormSchema(t);

  const passwordOnFocus = () => {
    /*
    if (!isPasswordValidated.current) {
      console.log('CALLED');
      trigger('password');
      isPasswordValidated.current = true;
    }*/

    showPasswordStrength();
  };

  const passwordOnBlur = () => {
    hidePasswordStrength();
  };

  const customActions: FieldActions<RegistrationFormValues> = {
    password: {
      onFocus: passwordOnFocus,

      onBlur: passwordOnBlur,
    },
  };

  const { formData, fieldProps, handleFormSubmit, isSubmitDisabled } =
    useBaseForm<RegistrationFormValues, RegistrationFormFieldProps>({
      fieldsConfig: userRegistrationFormConfig,
      formProps: {
        criteriaMode: 'all',
        mode: 'onBlur',
        resolver: zodResolver(schema),
      },
      isSubmitPending,
      fieldsDisabled,
      onSubmit,
      fieldActions: customActions,
    });

  const {
    formState: { errors, isValid },
    trigger,
  } = formData;

  const isPasswordValidated = useRef(false);

  /*
  useEffect(() => {
    if (!isPasswordValidated.current) return;
    updatePasswordErrors(
      (errors.password?.types?.custom as string[]) ?? [],
    );
  }, [errors.password, updatePasswordErrors]);
  */

  const resolvedFieldProps = {
    role: fieldProps.role,
    password: fieldProps.password,
    confirmPassword: fieldProps.confirmPassword,
    email: fieldProps.email,
  };

  return {
    errors,
    fieldProps: resolvedFieldProps,
    formProps: {
      isValid,
      handleFormSubmit,
      isSubmitDisabled,
    },
  };
};

export default useUserRegistrationForm;
