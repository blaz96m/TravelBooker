import { isFunction, isNil } from 'lodash-es';

export type LocalStorageService<TStorage> = {
  get: () => TStorage | null;
  set: (payload: TStorage) => void;
  remove: () => void;
};

const createLocalStorageService = <TStorage>(
  prefix: string,
  key: string,
  customSerializer?: (value: TStorage) => string,
  customParser?: (value: string) => TStorage,
): LocalStorageService<TStorage> => {
  const isClient = typeof window !== 'undefined';

  const localStorageKey = `${prefix}_${key}`;

  const customSerializerExists = isFunction(customSerializer);

  const customParserExists = isFunction(customParser);

  const handleSerialization = (payload: TStorage) => {
    try {
      if (customSerializerExists) {
        return customSerializer(payload);
      }
      return JSON.stringify(payload);
    } catch {
      throw Error(
        `An error ocurred while trying to serialize payload: ${payload} for local storage`,
      );
    }
  };

  const handleParsing = (value: string | null): TStorage | null => {
    if (isNil(value)) {
      return null;
    }
    try {
      if (customParserExists) {
        return customParser(value);
      }
      return JSON.parse(value);
    } catch {
      console.error(
        `Failed to parse value for key "${localStorageKey}" from local storage. Clearing corrupted entry.`,
      );
      localStorage.removeItem(localStorageKey);
      return null;
    }
  };

  const serverError = () => {
    throw Error(
      'localStorageService cannot be used in a server context.',
    );
  };

  const get = (): TStorage | null => {
    if (!isClient) serverError();
    const value = localStorage.getItem(localStorageKey);
    return handleParsing(value);
  };

  const set = (payload: TStorage) => {
    if (!isClient) serverError();
    if (isNil(payload)) {
      throw Error(
        'Cannot set a nil value in local storage. Use remove() to clear a key.',
      );
    }
    const serializedValue = handleSerialization(payload);
    localStorage.setItem(localStorageKey, serializedValue);
  };

  const remove = () => {
    if (!isClient) serverError();
    localStorage.removeItem(localStorageKey);
  };

  return {
    get,
    set,
    remove,
  };
};

export default createLocalStorageService;
