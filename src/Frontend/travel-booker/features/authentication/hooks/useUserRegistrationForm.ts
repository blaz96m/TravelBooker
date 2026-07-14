import { zodResolver } from '@hookform/resolvers/zod';
import createUserRegistrationFormSchema, {
  RegistrationFormValues,
} from '@/features/authentication/forms/schemas/userRegistrationFormSchema';
import { useEffect, useRef, useState } from 'react';
import BaseForm from '@/common/types/BaseForm';
import { FormHook } from '@/common/types/FormHook';
import useBaseForm from '@/infrastructure/hooks/useBaseForm';
import userRegistrationFormConfig from '@/features/authentication/forms/config/userRegistrationFormConfig';
import { isFunction } from 'lodash-es';
import { useTranslations } from 'next-intl';
import { useUserRegistrationActions } from '@/features/authentication/context/UserRegistrationContext';

interface RegistrationForm extends BaseForm<RegistrationFormValues> {
  isPasswordFieldFocused: boolean;
}

const useUserRegistrationForm: FormHook<
  RegistrationForm,
  RegistrationFormValues
> = ({ onSubmit, fieldsDisabled, isSubmitDisabled }) => {
  const t = useTranslations();

  const [isPasswordFieldFocused, setIsPasswordFieldFocused] =
    useState(false);

  const {
    showPasswordStrength,
    hidePasswordStrength,
    updatePasswordErrors,
  } = useUserRegistrationActions();

  const schema = createUserRegistrationFormSchema(t);

  const { formData, fieldProps, handleFormSubmit } =
    useBaseForm<RegistrationFormValues>({
      fieldsConfig: userRegistrationFormConfig,
      formProps: {
        criteriaMode: 'all',
        mode: 'onBlur',
        resolver: zodResolver(schema),
      },
      isSubmitDisabled,
      fieldsDisabled,
      onSubmit,
    });

  const {
    formState: { errors, isValid },
    trigger,
  } = formData;

  const isPasswordValidated = useRef(false);

  useEffect(() => {
    if (!isPasswordValidated.current) return;
    updatePasswordErrors(
      (errors.password?.types?.custom as string[]) ?? [],
    );
  }, [errors.password, updatePasswordErrors]);

  const onPasswordFocus = () => {
    if (!isPasswordValidated.current) {
      trigger('password');
      isPasswordValidated.current = true;
    }
    setIsPasswordFieldFocused(true);
    showPasswordStrength();
  };

  const customOnPasswordBlur = (
    e: React.FocusEvent<HTMLInputElement>,
  ) => {
    const defaultOnPasswordBlur = fieldProps.password.onBlur;
    if (isFunction(defaultOnPasswordBlur)) {
      defaultOnPasswordBlur(e);
    }
    setIsPasswordFieldFocused(false);
    hidePasswordStrength();
  };

  const customOnPasswordChange = (
    e: React.ChangeEvent<HTMLInputElement>,
  ) => {
    const defaultOnPasswordChange = fieldProps.password.onChange;
    if (isFunction(defaultOnPasswordChange)) {
      defaultOnPasswordChange(e);
    }
    trigger('password');
  };

  const resolvedFieldProps = {
    password: {
      ...fieldProps.password,
      onChange: customOnPasswordChange,
      onBlur: customOnPasswordBlur,
      onFocus: onPasswordFocus,
    },
    confirmPassword: fieldProps.confirmPassword,
    email: fieldProps.email,
  };

  return {
    errors,
    fieldProps: resolvedFieldProps,
    isValid,
    handleFormSubmit,
    isPasswordFieldFocused,
  };
};

export default useUserRegistrationForm;
