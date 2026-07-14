'use client';
import '@/common/styling/toast-notification.css';
import cn from '@/common/utils/cn';
import { ToastNotification as ToastNotificationType } from '@/common/types/notifications/ToastNotifications';
import ToastNotificationCounter from '@/common/components/notifications/ToastNotificationsCounter';
import {
  AlertTriangle,
  CheckCircle2,
  X,
  XCircle,
} from 'lucide-react';
import { motion } from 'framer-motion';
import { useEffect, useRef } from 'react';

const typeIcons = {
  success: <CheckCircle2 size={16} />,
  error: <XCircle size={16} />,
  warning: <AlertTriangle size={16} />,
};

type ToastNotificationProps = {
  removeNotification: (id: string) => void;
  notification: ToastNotificationType;
};

const ToastNotification = ({
  notification,
  removeNotification,
}: ToastNotificationProps) => {
  const timeoutIdRef = useRef<NodeJS.Timeout>(null);
  const startTimeRef = useRef<number>(0);
  const remainingRef = useRef<number>(notification.duration);

  useEffect(() => {
    startTimeRef.current = Date.now();
    timeoutIdRef.current = setTimeout(() => {
      removeNotification(notification.id);
      timeoutIdRef.current = null;
    }, remainingRef.current);

    return () => {
      if (timeoutIdRef.current) clearTimeout(timeoutIdRef.current);
    };
  }, [notification.id, notification.duration, removeNotification]);

  const handleMouseEnter = () => {
    clearTimeout(timeoutIdRef.current!);
    remainingRef.current -= Date.now() - startTimeRef.current;
  };

  const handleMouseLeave = () => {
    startTimeRef.current = Date.now();
    timeoutIdRef.current = setTimeout(() => {
      removeNotification(notification.id);
    }, remainingRef.current);
  };

  return (
    <div className="toast-notification__wrapper">
      <motion.div
        className={cn(
          'toast-notification',
          `toast-notification--${notification.type}`,
        )}
        initial={{ opacity: 0, x: 40 }}
        animate={{ opacity: 1, x: 0 }}
        exit={{ opacity: 0, x: 80 }}
        transition={{ duration: 0.28, ease: [0.22, 1, 0.36, 1] }}
        onMouseEnter={handleMouseEnter}
        onMouseLeave={handleMouseLeave}
      >
        <div className="toast-notification__body">
          <span className="toast-notification__icon">
            {typeIcons[notification.type]}
          </span>
          <p className="toast-notification__message">
            {notification.message}
          </p>
          <button
            className="toast-notification__dismiss"
            onClick={() => removeNotification(notification.id)}
          >
            <X size={14} />
          </button>
        </div>
        <div
          className="toast-notification__timer"
          style={
            {
              '--toast-duration': `${notification.duration}ms`,
            } as React.CSSProperties
          }
        />
      </motion.div>
      <ToastNotificationCounter />
    </div>
  );
};

export default ToastNotification;
