'use client';
import useToastNotifications from '@/common/hooks/useToastNotifications';
import { ToastNotification } from '@/common/types/notifications/ToastNotificationsTypes';
import { noop } from 'lodash-es';
import { createContext, use } from 'react';

type ToastNotificationsActions = {
  removeNotification: (id: string) => void;
  displaySuccess: (message: string, duration?: number) => void;
  displayError: (message: string, duration?: number) => void;
  displayWarning: (message: string, duration?: number) => void;
};

type ToastNotificationsState = {
  notificationList: ToastNotification[];
};

const ToastNotificationsStateContext =
  createContext<ToastNotificationsState>({
    notificationList: [],
  });

const ToastNotificationsActionsContext =
  createContext<ToastNotificationsActions>({
    removeNotification: noop,
    displaySuccess: noop,
    displayError: noop,
    displayWarning: noop,
  });

export const ToastNotificationsContextProvider = ({
  children,
}: {
  children: React.ReactNode;
}) => {
  const {
    displayError,
    displaySuccess,
    displayWarning,
    removeNotification,
    notificationList,
  } = useToastNotifications();

  const actions: ToastNotificationsActions = {
    displayError,
    displaySuccess,
    displayWarning,
    removeNotification,
  };

  const state: ToastNotificationsState = {
    notificationList,
  };

  return (
    <ToastNotificationsActionsContext value={actions}>
      <ToastNotificationsStateContext value={state}>
        {children}
      </ToastNotificationsStateContext>
    </ToastNotificationsActionsContext>
  );
};

export const useToastNotificationState = () =>
  use(ToastNotificationsStateContext);
export const useToastNotificationActions = () =>
  use(ToastNotificationsActionsContext);
