import { SubmitEventHandler } from 'react';
import cn from '@/common/utils/cn';
import Button from '@/common/components/Button';
import { useTranslations } from 'next-intl';

type FormLayoutProps = {
  handleFormSubmit: SubmitEventHandler<HTMLFormElement>;
  children: React.ReactNode;
  submitLabel?: string;
  customFooter?: React.ReactNode;
  isSubmitDisabled?: boolean;
  containerClassName?: string;
  footerClassName?: string;
};

type FormLayoutFooterProps = {
  isSubmitDisabled?: boolean;
  footerClassName?: string;
  submitLabel?: string;
};

const FormLayoutFooter = ({
  isSubmitDisabled,
  footerClassName,
  submitLabel,
}: FormLayoutFooterProps) => {
  const t = useTranslations();
  const submitBtnLabel = submitLabel
    ? submitLabel
    : t('COMMON.BUTTON.SUBMIT');
  return (
    <div className={cn('flex items-center gap-4', footerClassName)}>
      <Button
        disabled={isSubmitDisabled}
        type="submit"
        variant="primary"
      >
        {t(submitBtnLabel)}
      </Button>
    </div>
  );
};

const FormLayout = ({
  handleFormSubmit,
  containerClassName,
  children,
  submitLabel,
  isSubmitDisabled,
  footerClassName,
  customFooter,
}: FormLayoutProps) => {
  return (
    <form
      className={cn(containerClassName)}
      onSubmit={handleFormSubmit}
    >
      {children}

      {customFooter ? (
        customFooter
      ) : (
        <FormLayoutFooter
          isSubmitDisabled={isSubmitDisabled}
          footerClassName={footerClassName}
          submitLabel={submitLabel}
        />
      )}
    </form>
  );
};

export default FormLayout;
