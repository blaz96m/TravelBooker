import { defineRouting } from 'next-intl/routing';

export const routing = defineRouting({
  locales: ['en-us'],
  defaultLocale: 'en-us',
  localePrefix: 'as-needed',
});
