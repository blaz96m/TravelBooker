import Button from '@/common/components/Button';
import PageLayout from '@/common/components/layout/PageLayout';
import { CircleCheckBig } from 'lucide-react';

const RegisterSuccessPage = () => {
  return (
    <PageLayout className="flex justify-center items-center">
      <div className="flex flex-col items-center justify-center text-center max-w-lg ">
        <CircleCheckBig
          size={72}
          className="text-success-base mb-6"
        />
        <h1 className="text-4xl font-bold text-blue-950 tracking-tight mb-6">
          Your account has been created successfully!
        </h1>
        <p className="text-base text-muted mb-10">
          A confirmation link has been sent to your email address.
          Please check your inbox in order to proceed.
        </p>
      </div>
    </PageLayout>
  );
};

export default RegisterSuccessPage;
