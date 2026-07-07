'use client';
import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import useRegistrationForm from '@/features/authentication/hooks/useRegistrationForm';
import useRegistrationMutation from '@/features/authentication/hooks/useRegistrationMutation';
import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';
import { RegistrationFormValues } from '@/features/authentication/forms/schemas/registrationFormSchema';
import { SubmitHandler } from 'react-hook-form';
import { useRouter } from 'next/navigation';

const UserRegistrationForm = () => {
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

  const { errors, fieldProps, isValid, handleFormSubmit } =
    useRegistrationForm({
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
          hideErrorMessage={true}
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
        Create Account
      </Button>
    </form>
  );
};

export default UserRegistrationForm;
