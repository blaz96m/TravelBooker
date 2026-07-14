'use client';
import { noop } from 'lodash-es';
import { createContext, use, useState } from 'react';

type RegistrationState = {
  isPasswordStrengthSectionVisible: boolean;
  passwordErrorMessages: string[] | string | null;
};

type RegistrationActions = {
  showPasswordStrength: () => void;
  hidePasswordStrength: () => void;
  updatePasswordErrors: (messages: string[]) => void;
};

const RegistrationStateContext = createContext<RegistrationState>({
  isPasswordStrengthSectionVisible: false,
  passwordErrorMessages: null,
});

const RegistrationActionsContext = createContext<RegistrationActions>(
  {
    showPasswordStrength: noop,
    hidePasswordStrength: noop,
    updatePasswordErrors: noop,
  },
);

export const UserRegistrationContextProvider = ({
  children,
}: {
  children: React.ReactNode;
}) => {
  const [
    isPasswordStrengthSectionVisible,
    setIsPasswordStrengthSectionVisible,
  ] = useState(false);
  const [passwordErrorMessages, setPasswordErrorMessages] = useState<
    string[] | string | null
  >(null);

  const actions: RegistrationActions = {
    showPasswordStrength: () =>
      setIsPasswordStrengthSectionVisible(true),
    hidePasswordStrength: () =>
      setIsPasswordStrengthSectionVisible(false),
    updatePasswordErrors: (messages: string[]) =>
      setPasswordErrorMessages(messages),
  };

  const state: RegistrationState = {
    isPasswordStrengthSectionVisible,
    passwordErrorMessages,
  };

  return (
    <RegistrationActionsContext value={actions}>
      <RegistrationStateContext value={state}>
        {children}
      </RegistrationStateContext>
    </RegistrationActionsContext>
  );
};

export const useUserRegistrationState = () =>
  use(RegistrationStateContext);
export const useUserRegistrationActions = () =>
  use(RegistrationActionsContext);
