import { filter } from 'lodash-es';
import { useState } from 'react';
import {
  NotificationType,
  ToastNotification,
} from '@/common/types/notifications/ToastNotificationsTypes';

const DEFAULT_NOTIFICATION_DURATION_MS = 3000;

type UseToastNotificationsReturn = {
  notificationList: ToastNotification[];
  displaySuccess: (message: string, duration?: number) => void;
  displayError: (message: string, duration?: number) => void;
  displayWarning: (message: string, duration?: number) => void;
  removeNotification: (id: string) => void;
};

const useToastNotifications = (): UseToastNotificationsReturn => {
  const [notificationList, setNotificationList] = useState<
    ToastNotification[]
  >([]);

  const addNotification = (
    message: string,
    type: NotificationType,
    duration = DEFAULT_NOTIFICATION_DURATION_MS,
  ) => {
    const notificationId = crypto.randomUUID();

    const notification: ToastNotification = {
      message,
      type,
      id: notificationId,
      duration,
    };
    setNotificationList((prevState) => [...prevState, notification]);
  };

  const removeNotification = (id: string) =>
    setNotificationList((prevState) =>
      filter(prevState, (notification) => notification.id !== id),
    );

  const displaySuccess = (
    message: string,
    duration = DEFAULT_NOTIFICATION_DURATION_MS,
  ) => addNotification(message, 'success', duration);

  const displayError = (
    message: string,
    duration = DEFAULT_NOTIFICATION_DURATION_MS,
  ) => addNotification(message, 'error', duration);

  const displayWarning = (
    message: string,
    duration = DEFAULT_NOTIFICATION_DURATION_MS,
  ) => addNotification(message, 'warning', duration);

  return {
    displayError,
    displaySuccess,
    displayWarning,
    notificationList,
    removeNotification,
  };
};

export default useToastNotifications;
