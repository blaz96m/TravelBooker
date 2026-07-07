import cn from '@/common/utils/cn';

type InputErrorProps = {
  message: string;
  className?: string;
};

const InputErrorMessage = ({
  message,
  className,
}: InputErrorProps) => (
  <span className={cn('input--error-label', className)}>
    {message}
  </span>
);

export default InputErrorMessage;
