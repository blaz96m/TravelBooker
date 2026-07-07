import PageLoader from '@/common/components/layout/PageLoader';
import '@/common/styling/layout.css';
import cn from '@/common/utils/cn';

type PageLayoutProps = {
  children: React.ReactNode;
  className?: string;
  isLoading?: boolean;
};

const PageLayout = ({
  children,
  className,
  isLoading,
}: PageLayoutProps) => {
  return (
    <div className={cn('page-layout', className)}>
      {isLoading && <PageLoader />}
      {children}
    </div>
  );
};

export default PageLayout;
