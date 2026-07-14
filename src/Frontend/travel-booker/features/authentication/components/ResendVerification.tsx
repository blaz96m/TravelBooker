'use client';
import Button from '@/common/components/Button';
import useResendVerification from '@/features/authentication/hooks/useResendVerification';
import { useTranslations } from 'next-intl';

const ResendVerification = () => {
  const t = useTranslations('AUTH.LOGIN.VERIFICATION_PENDING');

  const {
    handleVerificationResend,
    isResendDisabled,
    resnedBtnDisabledCounter,
    isResendTimerActive,
  } = useResendVerification();

  return (
    <div className="flex items-center gap-2">
      <Button
        onClick={handleVerificationResend}
        variant="text"
        disabled={isResendDisabled}
      >
        {t('RESEND_BTN')}
      </Button>
      {isResendTimerActive && (
        <span className="text-base text-muted">
          ({resnedBtnDisabledCounter})
        </span>
      )}
    </div>
  );
};

export default ResendVerification;
