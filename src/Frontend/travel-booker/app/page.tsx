import '@/common/styling/button.css';
import '@/common/styling/landing.css';
import Navbar from './_components/landing/Navbar';
import HeroSection from './_components/landing/HeroSection';
import FeaturesSection from './_components/landing/FeaturesSection';
import AccountTypesSection from './_components/landing/CtaBanner';
import Footer from './_components/landing/Footer';

const HomePage = () => {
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
