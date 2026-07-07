import GLOBAL_FORM_ERROR_MESSAGES from '@/common/constants/globalFormErrorMessages';
import { FieldConfiguration } from '@/common/types/formConfiguration';
import { PASSWORD_SPECIAL_CHARACTERS } from '@/features/authentication/constants/formConstants';
import { includes, some } from 'lodash-es';

const emailFieldConfig = {
  fieldProps: {
    id: 'email',
    label: 'Email',
    placeholder: 'you@example.com',
  },
  validationType: 'onBlur',
  errorMessages: {
    required: 'The email field is required',
    tooLong: GLOBAL_FORM_ERROR_MESSAGES.EMAIL_TOO_LONG,
    invalidFormat: GLOBAL_FORM_ERROR_MESSAGES.INVALID_EMAIL,
  },
  constraints: {
    isRequired: true,
    maxLength: 320,
  },
} satisfies FieldConfiguration;

const confirmPasswordFieldConfig = {
  fieldProps: {
    id: 'confirmPassword',
    label: 'Confirm Password',
  },
  validationType: 'onBlur',
  constraints: {
    isRequired: true,
  },
  errorMessages: {
    required: 'The confirm password field is required!',
    passwordsDoNotMatch: "The passwords don't match!",
  },
} satisfies FieldConfiguration;

const passwordFieldConfig = {
  fieldProps: {
    id: 'password',
    label: 'Password',
  },
  validationType: 'onChange',
  errorMessages: {
    required: 'The password field is required!',
    missingUpperCaseChar:
      'Password must contain at least one uppercase character!',
    missingNumber:
      'Password must contain at least one numeric symbol',
    missingSpecialChar: `Password must contain at least one special character: ${PASSWORD_SPECIAL_CHARACTERS}`,
    tooShort: 'Password must be at least 6 characters long!',
  },
  constraints: {
    isRequired: true,
    minOneUpperCaseCharRegex: /[A-Z]/,
    minOneNumber: /\d/,
    minLength: 6,
  },
  validators: {
    containsOneSpecialCharMin: (input: string) =>
      some(input, (char) =>
        includes(PASSWORD_SPECIAL_CHARACTERS, char),
      ),
  },
} satisfies FieldConfiguration;

const registrationFormConfig = {
  email: emailFieldConfig,
  password: passwordFieldConfig,
  confirmPassword: confirmPasswordFieldConfig,
};

export default registrationFormConfig;
