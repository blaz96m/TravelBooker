import apiClient from '@/infrastructure/api/common/apiClient';
import { generateUrlFromTemplate } from '@/infrastructure/utils/api/urlHelpers';
import { HttpMethods } from '@/common/enums/httpMethods';
import { AxiosInstance } from 'axios';
import { each } from 'lodash-es';
import {
  ServiceSchema,
  ApiService,
  MethodConfig,
  QueryParameter,
} from '@/infrastructure/types/api/ApiServiceTypes';

type ServiceMethodArgs = {
  payload?: unknown;
  urlParams?: Record<string, QueryParameter>;
  customApiClient?: AxiosInstance;
};

const createApiService = <TApiService extends ApiService>(
  baseRoute: string,
  serviceSchema: ServiceSchema<TApiService>,
): TApiService => {
  const apiService: Record<
    string,
    (args?: ServiceMethodArgs) => Promise<unknown>
  > = {};

  each(serviceSchema, (config, key) => {
    apiService[key] = async (args: ServiceMethodArgs = {}) => {
      const { payload, urlParams, customApiClient } = args;
      return generateRequestMethod({
        methodConfig: {
          ...config,
          urlTemplate: `${baseRoute}/${config.urlTemplate}`,
        },
        requestPayload: payload,
        urlParams,
        customApiClient,
      });
    };
  });

  return apiService as TApiService;
};

type GenerateRequestMethodPayload = {
  methodConfig: MethodConfig;
  requestPayload?: unknown;
  urlParams?: Record<string, QueryParameter>;
  customApiClient?: AxiosInstance;
};

const generateRequestMethod = async ({
  methodConfig,
  customApiClient,
  urlParams,
  requestPayload,
}: GenerateRequestMethodPayload) => {
  const { urlTemplate, httpMethod, requestConfig } = methodConfig;

  const parsedUrl = generateUrlFromTemplate(urlTemplate, urlParams);
  const resolvedApiClient = customApiClient ?? apiClient;

  switch (httpMethod) {
    case HttpMethods.Get:
      return await resolvedApiClient.get(parsedUrl, requestConfig);
    case HttpMethods.Post:
      debugger;
      return await resolvedApiClient.post(
        parsedUrl,
        requestPayload,
        requestConfig,
      );
    case HttpMethods.Put:
      return await resolvedApiClient.put(
        parsedUrl,
        requestPayload,
        requestConfig,
      );
    case HttpMethods.Delete:
      return await resolvedApiClient.delete(parsedUrl, requestConfig);
    default:
      throw new Error(`Unsupported HTTP method: ${httpMethod}`);
  }
};

export default createApiService;
