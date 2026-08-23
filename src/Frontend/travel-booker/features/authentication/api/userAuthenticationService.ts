import UserRegistrationPayloadType from '@/features/authentication/types/UserRegistrationPayloadType';
import { UserLoginPayload } from '@/features/authentication/types/UserLoginPayload';
import createApiService from '@/infrastructure/api/common/createApiService';
import {
  ApiMethodWithPayload,
  ApiNoPayloadMethod,
  ServiceSchema,
} from '@/infrastructure/types/api/ApiServiceTypes';
import { HttpMethods } from '@/common/enums/httpMethods';

type UserAuthenticationService = {
  register: ApiMethodWithPayload<UserRegistrationPayloadType, void>;
  login: ApiMethodWithPayload<UserLoginPayload, string>;
  resendVerification: ApiMethodWithPayload<{ email: string }, void>;
  verifyAccount: ApiNoPayloadMethod<string>;
};

const userAuthenticationServiceSchema: ServiceSchema<UserAuthenticationService> =
  {
    login: {
      httpMethod: HttpMethods.Post,
      urlTemplate: 'login',
    },
    register: {
      httpMethod: HttpMethods.Post,
      urlTemplate: 'register',
    },
    resendVerification: {
      httpMethod: HttpMethods.Post,
      urlTemplate: 'resend-verification',
    },
    verifyAccount: {
      httpMethod: HttpMethods.Get,
      urlTemplate: 'verify-confirmation/{verificationToken}',
    },
  };

const userAuthenticationService =
  createApiService<UserAuthenticationService>(
    'user-account',
    userAuthenticationServiceSchema,
  );

export default userAuthenticationService;
