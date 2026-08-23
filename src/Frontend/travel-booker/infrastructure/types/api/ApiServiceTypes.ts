import { HttpMethods } from '@/common/enums/httpMethods';
import {
  AxiosInstance,
  AxiosRequestConfig,
  AxiosResponse,
} from 'axios';

export type QueryParameter = string | number | boolean;

export type MethodConfig = {
  httpMethod: HttpMethods;
  urlTemplate: string;
  requestConfig?: AxiosRequestConfig;
};

export type ServiceSchema<TApiService extends ApiService> = {
  [K in keyof TApiService]: MethodConfig;
};

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export type ApiService = Record<string, (args: any) => Promise<any>>;

type ApiMethod<TArgs, TResponse = void> = (
  args: TArgs,
) => Promise<AxiosResponse<TResponse>>;

type UrlParams = Record<string, QueryParameter>;

type ApiNoPayloadMethodParameters<
  TUrlParams extends UrlParams | void = void,
> = {
  urlParams?: TUrlParams;
  customApiClient?: AxiosInstance;
};

type ApiMethodWithPayloadParameters<
  TPayload,
  TUrlParams extends UrlParams | void = void,
> = {
  payload: TPayload;
  urlParams?: TUrlParams;
  customApiClient?: AxiosInstance;
};

export type ApiNoPayloadMethod<
  TResponse,
  TUrlParams extends UrlParams | void = void,
> = ApiMethod<ApiNoPayloadMethodParameters<TUrlParams>, TResponse>;

export type ApiMethodWithPayload<
  TPayload,
  TResponse,
  TUrlParams extends UrlParams | void = void,
> = ApiMethod<
  ApiMethodWithPayloadParameters<TPayload, TUrlParams>,
  TResponse
>;
