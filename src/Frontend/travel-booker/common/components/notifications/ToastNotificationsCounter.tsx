'use client';
import { useToastNotificationState } from '@/common/context/ToastNotificationContext';
import { size } from 'lodash-es';

const ToastNotificationCounter = () => {
  const { notificationList } = useToastNotificationState();
  const notificationListSize = size(notificationList);

  if (notificationListSize <= 1) return null;

  return (
    <div className="toast-notifications-counter">{notificationListSize}</div>
  );
};

export default ToastNotificationCounter;
