import { RadioInputOptions } from '@/common/types/input/RadioInputTypes';
import generateTranslationPath from '@/common/utils/generateTranslationPath';

const FORM_TRANS_PATH = 'AUTH.REGISTER.FORM';

export const PASSWORD_SPECIAL_CHARACTERS = '!@#$%^&*()';

export const ROLE_TYPES = {
  lister: 'lister',
  renter: 'renter',
};

export const roleRadioInputOptions: RadioInputOptions[] = [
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
];
