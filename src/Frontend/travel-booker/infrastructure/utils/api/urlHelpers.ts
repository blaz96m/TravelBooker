import { QueryParameter } from '@/infrastructure/types/api/ApiServiceTypes';
import {
  each,
  find,
  includes,
  isEmpty,
  isNil,
  replace,
  slice,
  split,
} from 'lodash-es';

export const parseUrlPathParams = (
  urlPath: string,
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  params: Record<string, any> = {},
) => {
  let paramStartIndex = urlPath.indexOf('{');
  const urlSections = split(urlPath, '/');
  let currentParamKey = '';

  let parsedUrlPath = urlPath;

  while (paramStartIndex != -1) {
    const paramEndIndex = urlPath.indexOf('}', paramStartIndex);
    if (paramEndIndex === -1) {
      throw Error(
        `Invalid URL Template passed brackets have no closing tag on position: ${paramStartIndex}`,
      );
    }
    const [paramKey, isOptional] = getUrlPathParam(
      urlPath,
      paramStartIndex + 1,
      paramEndIndex,
    );
    currentParamKey = paramKey;
    const paramsHaveKey = params?.hasOwnProperty(currentParamKey);
    const paramValue = params?.[currentParamKey];
    if (!isOptional && (isNil(paramValue) || paramValue === '')) {
      throw new Error(
        `Invalid path params supplied. The parameter: ${paramKey} is required!`,
      );
    }
    if (paramsHaveKey && isParamValid(paramValue)) {
      parsedUrlPath = replace(
        parsedUrlPath,
        `{${currentParamKey}}`,
        paramValue,
      );
    } else {
      const paramUrlSection = find(urlSections, (section) =>
        includes(section, `{${currentParamKey}`),
      );
      parsedUrlPath = replace(
        parsedUrlPath,
        `/${paramUrlSection}`,
        '',
      );
    }
    paramStartIndex = urlPath.indexOf('{', paramEndIndex);
  }

  return parsedUrlPath;
};

export const parseUrlQueryParams = (
  urlSection: string,
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  queryParams: Record<string, any> = {},
) => {
  let parsedUrlQueryParams = '';
  const urlQueryParamsList = split(urlSection, ',');
  each(urlQueryParamsList, (urlQueryParam) => {
    const queryParamValue = queryParams?.[urlQueryParam];
    if (isParamValid(queryParamValue)) {
      parsedUrlQueryParams += `${urlQueryParam}=${queryParamValue}&`;
    }
  });

  return !isEmpty(parsedUrlQueryParams)
    ? parsedUrlQueryParams.slice(0, -1)
    : '';
};

const getUrlPathParam = (
  urlTemplate: string,
  startIndex: number,
  endIndex: number,
): [string, boolean] => {
  // '*' marks an optional path param (e.g. `{hotelId*}`), not '?' - '?' is
  // the real path/query-string separator in the final URL, so
  // getUrlTemplateSections can keep splitting on it unambiguously.
  const isOptional = includes(
    slice(urlTemplate, startIndex, endIndex),
    '*',
  );
  if (isOptional) {
    endIndex -= 1;
  }
  const urlPathParam = urlTemplate.slice(startIndex, endIndex);
  return [urlPathParam, isOptional];
};

export const getUrlTemplateSections = (url: string) =>
  split(url, '?');

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export const isParamValid = (param: any) =>
  param != '' && param != undefined;

export const generateUrlFromTemplate = (
  urlTemplate: string,
  urlParams?: Record<string, QueryParameter>,
) => {
  const [urlPathSection, queryParamsSeciton] =
    getUrlTemplateSections(urlTemplate);

  const parsedUrlPath = parseUrlPathParams(urlPathSection, urlParams);

  const parsedQueryParams = parseUrlQueryParams(
    queryParamsSeciton,
    urlParams,
  );

  return !isEmpty(parsedQueryParams)
    ? `${parsedUrlPath}?${parsedQueryParams}`
    : parsedUrlPath;
};
