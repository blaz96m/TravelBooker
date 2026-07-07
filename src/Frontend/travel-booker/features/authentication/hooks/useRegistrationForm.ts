import { zodResolver } from '@hookform/resolvers/zod';
import registrationFormSchema, {
  RegistrationFormValues,
} from '@/features/authentication/forms/schemas/registrationFormSchema';
import { useEffect, useRef } from 'react';
import BaseForm from '@/common/types/BaseForm';
import { useRegistrationActions } from '@/features/authentication/context/RegistrationContext';
import { FormHook } from '@/common/types/FormHook';
import useBaseForm from '@/infrastructure/hooks/useBaseForm';
import registrationFormConfig from '@/features/authentication/forms/config/registrationFormConfig';
import { isFunction } from 'lodash-es';

interface RegistrationForm extends BaseForm<RegistrationFormValues> {
  isValid: boolean;
}

const useRegistrationForm: FormHook<
  RegistrationForm,
  RegistrationFormValues
> = ({ onSubmit, fieldsDisabled, isSubmitDisabled }) => {
  const {
    showPasswordStrength,
    hidePasswordStrength,
    updatePasswordErrors,
  } = useRegistrationActions();

  const { formData, fieldProps } =
    useBaseForm<RegistrationFormValues>({
      fieldsConfig: registrationFormConfig,
      formProps: {
        criteriaMode: 'all',
        mode: 'onBlur',
        resolver: zodResolver(registrationFormSchema),
      },
      isSubmitDisabled,
      fieldsDisabled,
    });

  const {
    handleSubmit,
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
    showPasswordStrength();
  };

  const customOnPasswordBlur = (
    e: React.FocusEvent<HTMLInputElement>,
  ) => {
    const defaultOnPasswordBlur = fieldProps.password.onBlur;
    if (isFunction(defaultOnPasswordBlur)) {
      defaultOnPasswordBlur(e);
    }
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
    handleFormSubmit: handleSubmit(onSubmit),
  };
};

export default useRegistrationForm;
