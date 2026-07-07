'use client';
import ToastNotification from '@/common/components/notifications/ToastNotification';
import {
  useToastNotificationActions,
  useToastNotificationState,
} from '@/common/context/ToastNotificationContext';
import { AnimatePresence } from 'framer-motion';
import { head } from 'lodash-es';
import '@/common/styling/toast-notification.css';

const ToastNotificationCenter = () => {
  const { removeNotification } = useToastNotificationActions();
  const { notificationList } = useToastNotificationState();

  const displayedNotification = head(notificationList);

  return (
    <div className="toast-notification-center">
      <AnimatePresence mode="wait">
        {displayedNotification && (
          <ToastNotification
            key={displayedNotification.id}
            notification={displayedNotification}
            removeNotification={removeNotification}
          />
        )}
      </AnimatePresence>
    </div>
  );
};

export default ToastNotificationCenter;
