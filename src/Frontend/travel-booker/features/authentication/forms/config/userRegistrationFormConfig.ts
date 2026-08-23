import { FormFieldTypes } from '@/common/enums/formFieldTypes';
import {
  InputFieldConfiguration,
  RadioGroupInputFieldConfiguration,
} from '@/common/types/form/FormConfigurationTypes';
import generateTranslationPath from '@/common/utils/generateTranslationPath';
import {
  PASSWORD_SPECIAL_CHARACTERS,
  ROLE_TYPES,
} from '@/features/authentication/constants/formConstants';
import { includes, some } from 'lodash-es';

const FORM_TRANS_PATH = 'AUTH.REGISTER.FORM';

const roleFieldConfig = {
  type: FormFieldTypes.RadioGroup,
  label: 'AUTH.REGISTER.FORM.ROLE.LABEL',
  errorMessages: {
    required: 'AUTH.REGISTER.FORM.ROLE.ERRORS.REQUIRED',
  },
  constraints: {
    isRequired: true,
  },
  radioOptions: [
    {
      label: generateTranslationPath(
        FORM_TRANS_PATH,
        'ROLE.OPTIONS.RENTER',
      ),
      value: ROLE_TYPES.renter,
    },
    {
      label: generateTranslationPath(
        FORM_TRANS_PATH,
        'ROLE.OPTIONS.LISTER',
      ),
      value: ROLE_TYPES.lister,
    },
  ],
} satisfies RadioGroupInputFieldConfiguration;

const emailFieldConfig = {
  type: FormFieldTypes.Text,
  id: 'email',
  label: 'AUTH.REGISTER.FORM.EMAIL.LABEL',
  placeholder: 'AUTH.REGISTER.FORM.EMAIL.PLACEHOLDER',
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
} satisfies InputFieldConfiguration;

const confirmPasswordFieldConfig = {
  type: FormFieldTypes.Text,
  id: 'confirmPassword',
  label: 'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.LABEL',
  validationType: 'onBlur',
  constraints: {
    isRequired: true,
  },
  errorMessages: {
    required: 'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.ERRORS.REQUIRED',
    passwordsDoNotMatch:
      'AUTH.REGISTER.FORM.CONFIRM_PASSWORD.ERRORS.MISMATCH',
  },
} satisfies InputFieldConfiguration;

const passwordFieldConfig = {
  type: FormFieldTypes.Text,
  id: 'password',
  label: 'AUTH.REGISTER.FORM.PASSWORD.LABEL',
  validationType: 'onChange',
  showErrorOnBlur: true,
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
} satisfies InputFieldConfiguration;

export const userRegistrationFormConfig = {
  role: roleFieldConfig,
  email: emailFieldConfig,
  password: passwordFieldConfig,
  confirmPassword: confirmPasswordFieldConfig,
};
