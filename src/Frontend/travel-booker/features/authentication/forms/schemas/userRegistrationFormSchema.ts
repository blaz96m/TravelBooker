import { ROLE_TYPES } from '@/features/authentication/constants/formConstants';
import { userRegistrationFormConfig } from '@/features/authentication/forms/config/userRegistrationFormConfig';
import { map } from 'lodash-es';
import * as z from 'zod';

const { email, password, confirmPassword } =
  userRegistrationFormConfig;

export const createUserRegistrationFormSchema = (
  t: (key: string) => string,
) =>
  z
    .object({
      role: z.enum([ROLE_TYPES.renter, ROLE_TYPES.lister]),
      email: z
        .string()
        .min(1, { error: t(email.errorMessages.required) })
        .email({ error: t(email.errorMessages.invalidFormat) })
        .max(email.constraints.maxLength, {
          error: t(email.errorMessages.tooLong),
        }),
      password: z
        .string({ error: t(password.errorMessages.required) })
        .superRefine((val, ctx) => {
          if (val.length < password.constraints.minLength)
            ctx.addIssue({
              code: 'custom',
              message: t(password.errorMessages.tooShort),
            });
          if (
            !password.constraints.minOneUpperCaseCharRegex.test(val)
          )
            ctx.addIssue({
              code: 'custom',
              message: t(password.errorMessages.missingUpperCaseChar),
            });
          if (!password.constraints.minOneNumber.test(val))
            ctx.addIssue({
              code: 'custom',
              message: t(password.errorMessages.missingNumber),
            });
          if (!password.validators.containsOneSpecialCharMin(val))
            ctx.addIssue({
              code: 'custom',
              message: t(password.errorMessages.missingSpecialChar),
            });
        }),
      confirmPassword: z
        .string()
        .min(1, { error: t(confirmPassword.errorMessages.required) }),
    })
    .superRefine((data, ctx) => {
      if (data.password !== data.confirmPassword) {
        ctx.addIssue({
          code: 'custom',
          message: t(
            confirmPassword.errorMessages.passwordsDoNotMatch,
          ),
          path: ['confirmPassword'],
        });
      }
    });

export type RegistrationFormValues = z.infer<
  ReturnType<typeof createUserRegistrationFormSchema>
>;

export default createUserRegistrationFormSchema;
