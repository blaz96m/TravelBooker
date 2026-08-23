'use client';
import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import useUserRegistrationForm from '@/features/authentication/hooks/useUserRegistrationForm';
import useRegistrationMutation from '@/features/authentication/hooks/useUserRegistrationMutation';
import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';
import { RegistrationFormValues } from '@/features/authentication/forms/schemas/userRegistrationFormSchema';
import { SubmitHandler } from 'react-hook-form';
import { useTranslations } from 'next-intl';
import FormRadioGroupElement from '@/common/components/form/FormRadioGroupElement';
import FormLayout from '@/common/components/form/FormLayout';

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

  const { errors, fieldProps, formProps } = useUserRegistrationForm({
    onSubmit: handleRegistration,
    fieldsDisabled: isPending,
    isSubmitPending: isPending,
  });

  return (
    <FormLayout
      containerClassName="auth-form"
      footerClassName="justify-center"
      customFooter={
        <Button
          disabled={formProps.isSubmitDisabled}
          type="submit"
          variant="primary"
        >
          {t('SUBMIT')}
        </Button>
      }
      {...formProps}
    >
      {/*
      <FormRadioGroupElement
        errors={errors.role}
        {...fieldProps.role}
      />*/}
      <SchemaInputField
        isFloatingLabel
        type="email"
        errors={errors.email}
        {...fieldProps.email}
      />
      <div className="auth-form__password-group">
        <SchemaInputField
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
    </FormLayout>
  );
};

export default UserRegistrationForm;
