'use client';
import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import useUserRegistrationForm from '@/features/authentication/hooks/useUserRegistrationForm';
import useRegistrationMutation from '@/features/authentication/hooks/useUserRegistrationMutation';
import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';
import { RegistrationFormValues } from '@/features/authentication/forms/schemas/userRegistrationFormSchema';
import { SubmitHandler } from 'react-hook-form';
import { useTranslations } from 'next-intl';

const UserRegistrationForm = () => {
  const t = useTranslations('AUTH.REGISTER.FORM');
  const { mutate, isPending } = useRegistrationMutation();

  const handleRegistration: SubmitHandler<RegistrationFormValues> = (
    data,
  ) => {
    const payload: UserRegistrationPayloadType = {
      email: data.email,
      password: data.password,
    };
    return mutate(payload);
  };

  const {
    errors,
    fieldProps,
    isValid,
    handleFormSubmit,
    isPasswordFieldFocused,
  } = useUserRegistrationForm({
    onSubmit: handleRegistration,
    fieldsDisabled: isPending,
    isSubmitDisabled: isPending,
  });

  return (
    <form className="auth-form" onSubmit={handleFormSubmit}>
      <SchemaInputField
        isFloatingLabel
        type="email"
        errors={errors.email}
        {...fieldProps.email}
      />
      <div className="auth-form__password-group">
        <SchemaInputField
          hideErrorMessage={isPasswordFieldFocused}
          isFloatingLabel
          autoComplete="new-password"
          type="password"
          errors={errors.password}
          {...fieldProps.password}
        />
      </div>
      <SchemaInputField
        errors={errors.confirmPassword}
        type="password"
        isFloatingLabel
        {...fieldProps.confirmPassword}
      />
      <Button
        disabled={!isValid || isPending}
        type="submit"
        variant="primary"
      >
        {t('SUBMIT')}
      </Button>
    </form>
  );
};

export default UserRegistrationForm;
