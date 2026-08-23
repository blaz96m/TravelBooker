'use client';

import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import FormLayout from '@/common/components/form/FormLayout';
import useUserLoginForm from '@/features/authentication/hooks/useUserLoginForm';
import useUserLoginMutation from '@/features/authentication/hooks/useUserLoginMutation';
import { useTranslations } from 'next-intl';

const UserLoginForm = () => {
  const t = useTranslations('AUTH.LOGIN');

  const { mutate, isPending } = useUserLoginMutation();

  const { errors, fieldProps, formProps } = useUserLoginForm({
    onSubmit: (data) => mutate(data),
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
    </FormLayout>
  );
};

export default UserLoginForm;
