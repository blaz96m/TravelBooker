import { FormFieldTypes } from '@/common/enums/formFieldTypes';
import { InputFieldConfiguration } from '@/common/types/form/FormConfigurationTypes';
import generateTranslationPath from '@/common/utils/generateTranslationPath';

const BASE_TRANS_PATH = 'AUTH.LOGIN.FORM';

const PASSWORD_FIELD_TRANS_PATH = generateTranslationPath(
  BASE_TRANS_PATH,
  'PASSWORD',
);

const EMAIL_FIELD_TRANS_PATH = generateTranslationPath(
  BASE_TRANS_PATH,
  'EMAIL',
);

const emailFieldConfig = {
  type: FormFieldTypes.Text,
  id: 'email',
  label: generateTranslationPath(EMAIL_FIELD_TRANS_PATH, 'LABEL'),
  placeholder: generateTranslationPath(
    EMAIL_FIELD_TRANS_PATH,
    'PLACEHOLDER',
  ),
  validationType: 'onChange',
  showErrorOnBlur: true,
  errorMessages: {
    required: generateTranslationPath(
      EMAIL_FIELD_TRANS_PATH,
      'ERRORS.REQUIRED',
    ),

    invalid: generateTranslationPath(
      EMAIL_FIELD_TRANS_PATH,
      'ERRORS.INVALID',
    ),
  },
  constraints: {
    isRequired: true,
    maxLength: 320,
  },
} satisfies InputFieldConfiguration;

const passwordFieldConfig = {
  type: FormFieldTypes.Text,
  id: 'password',
  label: generateTranslationPath(PASSWORD_FIELD_TRANS_PATH, 'LABEL'),
  placeholder: generateTranslationPath(
    PASSWORD_FIELD_TRANS_PATH,
    'PLACEHOLDER',
  ),
  validationType: 'onChange',
  errorMessages: {
    required: generateTranslationPath(
      PASSWORD_FIELD_TRANS_PATH,
      'ERRORS.REQUIRED',
    ),
  },
  constraints: {
    isRequired: true,
  },
} satisfies InputFieldConfiguration;

const userLoginFormConfig = {
  email: emailFieldConfig,
  password: passwordFieldConfig,
};

export default userLoginFormConfig;
