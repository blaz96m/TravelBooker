import ToastNotificationCenter from '@/common/components/notifications/ToastNotificationCenter';
import { ToastNotificationsContextProvider } from '@/common/context/ToastNotificationContext';
import '@/common/styling/app.css';
import ReactQueryProvider from '@/infrastructure/react-query/ReactQueryProvider';

const RootLayout = ({ children }: { children: React.ReactNode }) => {
  return (
    <html lang="en">
      <body>
        <ToastNotificationsContextProvider>
          <ReactQueryProvider>
            <ToastNotificationCenter />
            {children}
          </ReactQueryProvider>
        </ToastNotificationsContextProvider>
      </body>
    </html>
  );
};

export default RootLayout;
