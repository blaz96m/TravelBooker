import '@/common/styling/button.css';
import '@/common/styling/landing.css';
import AccountTypesSection from '@/features/landing-page/components/CtaBanner';
import FeaturesSection from '@/features/landing-page/components/FeaturesSection';
import Footer from '@/features/landing-page/components/Footer';
import HeroSection from '@/features/landing-page/components/HeroSection';
import Navbar from '@/features/landing-page/components/Navbar';
import { setRequestLocale } from 'next-intl/server';

type Props = {
  params: Promise<{ locale: string }>;
};

const HomePage = async ({ params }: Props) => {
  const { locale } = await params;
  setRequestLocale(locale);

  return (
    <>
      <Navbar />
      <main>
        <HeroSection />
        <FeaturesSection />
        <AccountTypesSection />
      </main>
      <Footer />
    </>
  );
};

export default HomePage;
