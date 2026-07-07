import * as z from 'zod';
import registrationFormConfig from '@/features/authentication/forms/config/registrationFormConfig';

export type RegistrationFormValues = z.infer<
  typeof registrationFormSchema
>;

const { errorMessages: emailErrors, constraints: emailConstraints } =
  registrationFormConfig.email;
const {
  errorMessages: passwordErrors,
  constraints: passwordConstraints,
  validators: passwordValidators,
} = registrationFormConfig.password;

const { errorMessages: confirmPasswordErrorMessages } =
  registrationFormConfig.confirmPassword;

export const registrationFormSchema = z
  .object({
    email: z
      .string()
      .min(1, { error: emailErrors.required })
      .email({ error: emailErrors.invalidFormat })
      .max(emailConstraints.maxLength, {
        error: emailErrors.tooLong,
      }),
    password: z
      .string({
        error: passwordErrors.required,
      })
      .superRefine((val, ctx) => {
        if (val.length < passwordConstraints.minLength) {
          ctx.addIssue({
            code: 'custom',
            message: passwordErrors.tooShort,
          });
        }
        if (!passwordConstraints.minOneUpperCaseCharRegex.test(val))
          ctx.addIssue({
            code: 'custom',
            message: passwordErrors.missingUpperCaseChar,
          });
        if (!passwordConstraints.minOneNumber.test(val))
          ctx.addIssue({
            code: 'custom',
            message: passwordErrors.missingNumber,
          });
        if (!passwordValidators.containsOneSpecialCharMin(val))
          ctx.addIssue({
            code: 'custom',
            message: passwordErrors.missingSpecialChar,
          });
      }),
    confirmPassword: z
      .string()
      .min(1, { error: confirmPasswordErrorMessages.required }),
  })
  .refine((data) => data.password === data.confirmPassword, {
    error: confirmPasswordErrorMessages.passwordsDoNotMatch,
    path: ['confirmPassword'],
  });

export default registrationFormSchema;
