'use client';

import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import useUserLoginForm from '@/features/authentication/hooks/useUserLoginForm';
import useUserLoginMutation from '@/features/authentication/hooks/useUserLoginMutation';
import { useTranslations } from 'next-intl';

const UserLoginForm = () => {
  const t = useTranslations('AUTH.LOGIN');

  const { mutate, isPending } = useUserLoginMutation();

  const { errors, fieldProps, handleFormSubmit, isValid } =
    useUserLoginForm({
      onSubmit: (data) => mutate(data),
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
      <SchemaInputField
        isFloatingLabel
        type="password"
        autoComplete="new-password"
        errors={errors.password}
        {...fieldProps.password}
      />
      <Button
        disabled={!isValid || isPending}
        type="submit"
        variant="primary"
      >
        {t('FORM.SUBMIT')}
      </Button>
    </form>
  );
};

export default UserLoginForm;
