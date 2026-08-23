import '@/common/styling/button.css';
import cn from '@/common/utils/cn';

type ButtonVariant =
  | 'primary'
  | 'ghost'
  | 'white'
  | 'ghost-white'
  | 'text';

interface ButtonProps extends React.ComponentPropsWithRef<'button'> {
  variant?: ButtonVariant;
  size?: 'default' | 'lg';
  type?: 'button' | 'submit';
  children: React.ReactNode;
}

const Button = ({
  variant = 'primary',
  size,
  type = 'button',
  children,
  ...rest
}: ButtonProps) => {
  const className = cn(
    'btn',
    `btn--${variant}`,
    `${size ? 'btn--lg' : `btn--${size}`}`,
  );

  return (
    <button type={type} className={className} {...rest}>
      {children}
    </button>
  );
};

export default Button;
