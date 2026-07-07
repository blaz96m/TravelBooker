'use client';

import Button from '@/common/components/Button';
import SchemaInputField from '@/common/components/form/FormInputElement';
import Link from 'next/link';

const LoginForm = () => {
  return (
    <form className="auth-form">
      <SchemaInputField
        id="email"
        label="Email address"
        type="email"
        placeholder="you@example.com"
        autoComplete="email"
      />
      <SchemaInputField
        id="password"
        label="Password"
        type="password"
        placeholder="••••••••"
        autoComplete="current-password"
      />
      <Button type="submit" variant="primary">
        Sign In
      </Button>
      <p className="auth-form__footer">
        Don't have an account?{' '}
        <Link href="/register">Create one</Link>
      </p>
    </form>
  );
};

export default LoginForm;
