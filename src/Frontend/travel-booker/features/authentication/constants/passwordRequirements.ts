import generateTranslationPath from '@/common/utils/generateTranslationPath';

const REQUIREMENTS_TRANS_PATH = 'AUTH.REGISTER.PASSWORD_REQUIREMENTS';

const PASSWORD_ERRORS_TRANS_PATH =
  'AUTH.REGISTER.FORM.PASSWORD.ERRORS';

const PASSWORD_REQUIREMENTS = [
  {
    id: generateTranslationPath(
      PASSWORD_ERRORS_TRANS_PATH,
      'TOO_SHORT',
    ),
    label: generateTranslationPath(
      REQUIREMENTS_TRANS_PATH,
      'MIN_LENGTH',
    ),
  },
  {
    id: generateTranslationPath(
      PASSWORD_ERRORS_TRANS_PATH,
      'MISSING_UPPERCASE',
    ),
    label: generateTranslationPath(
      REQUIREMENTS_TRANS_PATH,
      'UPPERCASE',
    ),
  },
  {
    id: generateTranslationPath(
      PASSWORD_ERRORS_TRANS_PATH,
      'MISSING_NUMBER',
    ),
    label: generateTranslationPath(REQUIREMENTS_TRANS_PATH, 'NUMBER'),
  },
  {
    id: generateTranslationPath(
      PASSWORD_ERRORS_TRANS_PATH,
      'MISSING_SPECIAL',
    ),
    label: generateTranslationPath(
      REQUIREMENTS_TRANS_PATH,
      'SPECIAL',
    ),
  },
];

export default PASSWORD_REQUIREMENTS;
