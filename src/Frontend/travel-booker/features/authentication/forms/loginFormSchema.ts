/*
import * as z from 'zod';
import { EMAIL_MAX_CHARS, ERROR_MESSAGES } from '@/features/authentication/constants/formConstants';

const loginFormSchema = z.object({
  email: z
    .email({ error: ERROR_MESSAGES.INVALID_EMAIL })
    .max(EMAIL_MAX_CHARS, ERROR_MESSAGES.EMAIL_TOO_LONG),
  password: z.string().refine((val) => {}),
});
*/
