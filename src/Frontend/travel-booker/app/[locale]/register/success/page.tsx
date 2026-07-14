import PageLayout from '@/common/components/layout/PageLayout';
import { getTranslations, setRequestLocale } from 'next-intl/server';
import { CircleCheckBig } from 'lucide-react';

type Props = { params: Promise<{ locale: string }> };

const RegisterSuccessPage = async ({ params }: Props) => {
  const { locale } = await params;
  setRequestLocale(locale);

  const t = await getTranslations('AUTH.REGISTER_SUCCESS');

  return (
    <PageLayout className="flex justify-center items-center">
      <div className="flex flex-col items-center justify-center text-center max-w-lg">
        <CircleCheckBig size={72} className="text-success-base mb-6" />
        <h1 className="text-4xl font-bold text-blue-950 tracking-tight mb-6">
          {t('HEADING')}
        </h1>
        <p className="text-base text-muted mb-10">
          {t('BODY')}
        </p>
      </div>
    </PageLayout>
  );
};

export default RegisterSuccessPage;
