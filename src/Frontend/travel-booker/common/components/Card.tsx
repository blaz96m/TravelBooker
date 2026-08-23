import '@/common/styling/card.css';
import cn from '@/common/utils/cn';
import { isEmpty } from 'lodash-es';

type HeaderPositions = 'left' | 'center' | 'right';
type SizeVariant = 'x-sml' | 'sml' | 'med' | 'lg' | 'xlg';

type CardProps = {
  size?: SizeVariant;
  className?: string;
  children: React.ReactNode;
};

type HeaderProps = {
  children?: React.ReactNode;
  title?: string;
  customTitle?: React.ReactNode;
  className?: string;
  position?: HeaderPositions;
  showSeperator?: boolean;
};

type BodyProps = {
  className?: string;
  children: React.ReactNode;
};

type FooterProps = {
  className?: string;
  children: React.ReactNode;
};

const Header = ({
  children,
  title,
  customTitle,
  className = '',
  position = 'left',
  showSeperator = true,
}: HeaderProps) => {
  const headerClassName = cn(
    `header text-${position}`,
    className,
    showSeperator ? 'mb-5' : 'mb-10',
  );
  return (
    <div className={headerClassName}>
      {!isEmpty(title) && isEmpty(customTitle) && (
        <h1 className="title">{title}</h1>
      )}
      {!isEmpty(customTitle) && customTitle}
      {!isEmpty(children) && children}
      {showSeperator && <div className="seperator"></div>}
    </div>
  );
};

const Body = ({ children, className = '' }: BodyProps) => {
  const bodyClassName = cn('mb-6', className);
  return <div className={bodyClassName}>{children}</div>;
};

const Footer = ({ children, className = '' }: FooterProps) => {
  const footerClassName = cn(className);
  return <div className={footerClassName}>{children}</div>;
};

const Card = ({
  children,
  className = '',
  size = 'med',
}: CardProps) => {
  const containerClassName = cn('card', size, className);
  return <div className={containerClassName}>{children}</div>;
};

Card.Header = Header;
Card.Body = Body;
Card.Footer = Footer;

export default Card;
