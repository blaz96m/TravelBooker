import { FieldConfiguration } from '@/common/types/formConfiguration';
import { PASSWORD_SPECIAL_CHARACTERS } from '@/features/authentication/constants/formConstants';
import { includes, some } from 'lodash-es';

const emailFieldConfig = {
  fieldProps: {
    id: 'email',
    label: 'AUTH.REGISTER.FORM.EMAIL.LABEL',
    placeholder: 'AUTH.REGISTER.FORM.EMAIL.PLACEHOLDER',
  },
  validationType: 'onBlur',
  errorMessages: {
    required: 'AUTH.REGISTER.FORM.EMAIL.ERRORS.REQUIRED',
    tooLong: 'AUTH.REGISTER.FORM.EMAIL.ERRORS.TOO_LONG',
    invalidFormat: 'AUTH.REGISTER.FORM.EMAIL.ERRORS.INVALID',
  },
  constraints: {
    isRequired: true,
    maxLength: 320,
  },
} satisfies FieldConfiguration;

const confirmPasswordFieldConfig = {
  fieldProps: {
    id: 'confirmPassword',
    label: 'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.LABEL',
  },
  validationType: 'onBlur',
  constraints: {
    isRequired: true,
  },
  errorMessages: {
    required: 'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.ERRORS.REQUIRED',
    passwordsDoNotMatch:
      'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.ERRORS.MISMATCH',
  },
} satisfies FieldConfiguration;

const passwordFieldConfig = {
  fieldProps: {
    id: 'password',
    label: 'AUTH.REGISTER.FORM.PASSWORD.LABEL',
  },
  validationType: 'onChange',
  errorMessages: {
    required: 'AUTH.REGISTER.FORM.PASSWORD.ERRORS.REQUIRED',
    tooShort: 'AUTH.REGISTER.FORM.PASSWORD.ERRORS.TOO_SHORT',
    missingUpperCaseChar:
      'AUTH.REGISTER.FORM.PASSWORD.ERRORS.MISSING_UPPERCASE',
    missingNumber:
      'AUTH.REGISTER.FORM.PASSWORD.ERRORS.MISSING_NUMBER',
    missingSpecialChar:
      'AUTH.REGISTER.FORM.PASSWORD.ERRORS.MISSING_SPECIAL',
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

const userRegistrationFormConfig = {
  email: emailFieldConfig,
  password: passwordFieldConfig,
  confirmPassword: confirmPasswordFieldConfig,
};

export default userRegistrationFormConfig;
