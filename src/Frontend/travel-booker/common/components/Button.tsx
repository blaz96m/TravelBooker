import '@/common/styling/button.css';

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
  const classes = [
    'btn',
    `btn--${variant}`,
    size === 'lg' ? 'btn--lg' : '',
  ]
    .filter(Boolean)
    .join(' ');

  return (
    <button type={type} className={classes} {...rest}>
      {children}
    </button>
  );
};

export default Button;
