import ToastNotificationCenter from '@/common/components/notifications/ToastNotificationCenter';
import { ToastNotificationsContextProvider } from '@/common/context/ToastNotificationContext';
import ReactQueryProvider from '@/infrastructure/react-query/ReactQueryProvider';
import { routing } from '@/i18n/routing';
import { hasLocale, NextIntlClientProvider } from 'next-intl';
import { getMessages, setRequestLocale } from 'next-intl/server';
import { notFound } from 'next/navigation';

type Props = {
  children: React.ReactNode;
  params: Promise<{ locale: string }>;
};

const LocaleLayout = async ({ children, params }: Props) => {
  const { locale } = await params;

  if (!hasLocale(routing.locales, locale)) notFound();

  setRequestLocale(locale);
  const messages = await getMessages();

  return (
    <html lang={locale}>
      <body>
        <NextIntlClientProvider messages={messages}>
          <ToastNotificationsContextProvider>
            <ReactQueryProvider>
              <ToastNotificationCenter />
              {children}
            </ReactQueryProvider>
          </ToastNotificationsContextProvider>
        </NextIntlClientProvider>
      </body>
    </html>
  );
};

export default LocaleLayout;
