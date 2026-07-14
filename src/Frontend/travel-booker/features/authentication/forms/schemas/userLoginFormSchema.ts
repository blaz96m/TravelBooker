import loginFormConfig from '@/features/authentication/forms/config/userLoginFormConfig';
import * as z from 'zod';

const { errorMessages: emailErrors } = loginFormConfig.email;

const { errorMessages: passwordErrors } = loginFormConfig.password;

export const createUserLoginFormSchema = (
  t: (key: string) => string,
) => {
  return z.object({
    email: z
      .string()
      .min(1, { error: t(emailErrors.required) })
      .email({ error: t(emailErrors.invalid) }),
    password: z
      .string()
      .min(1, { error: t(passwordErrors.required) }),
  });
};

export type UserLoginFormValues = z.infer<
  ReturnType<typeof createUserLoginFormSchema>
>;

export default createUserLoginFormSchema;
