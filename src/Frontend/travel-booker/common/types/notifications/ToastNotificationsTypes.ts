export type NotificationType = 'success' | 'error' | 'warning';

export type ToastNotification = {
  id: string;
  type: NotificationType;
  message: string;
  duration: number;
};
