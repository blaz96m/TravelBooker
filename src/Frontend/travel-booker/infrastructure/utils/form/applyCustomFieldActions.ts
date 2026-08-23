import {
  FieldActions,
  ResolvedFieldProps,
} from '@/common/types/form/FormHookTypes';
import { isFunction } from 'lodash-es';
import { FieldValues, Path } from 'react-hook-form';

const applyCustomFieldActions = <
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
>(
  fieldProps: TFieldProps[Path<TFieldValues>],
  customActions: FieldActions<TFieldValues>[Path<TFieldValues>] | null,
): TFieldProps[Path<TFieldValues>] => {
  if (!customActions) {
    return fieldProps;
  }

  const { onChange, onFocus, onBlur, onKeyDown, onKeyUp } = fieldProps;
  const {
    onChange: customOnChange,
    onFocus: customOnFocus,
    onBlur: customOnBlur,
    onKeyDown: customOnKeyDown,
    onKeyUp: customOnKeyUp,
  } = customActions;

  return {
    ...fieldProps,
    onChange: isFunction(customOnChange)
      ? (e: React.ChangeEvent<HTMLInputElement>) => {
          if (isFunction(onChange)) onChange(e);
          customOnChange(e);
        }
      : onChange,
    onFocus: isFunction(customOnFocus)
      ? (e: React.FocusEvent<HTMLInputElement>) => {
          if (isFunction(onFocus)) onFocus(e);
          customOnFocus(e);
        }
      : onFocus,
    onBlur: isFunction(customOnBlur)
      ? (e: React.FocusEvent<HTMLInputElement>) => {
          if (isFunction(onBlur)) onBlur(e);
          customOnBlur(e);
        }
      : onBlur,
    onKeyDown: isFunction(customOnKeyDown)
      ? (e: React.KeyboardEvent<HTMLInputElement>) => {
          if (isFunction(onKeyDown)) onKeyDown(e);
          customOnKeyDown(e);
        }
      : onKeyDown,
    onKeyUp: isFunction(customOnKeyUp)
      ? (e: React.KeyboardEvent<HTMLInputElement>) => {
          if (isFunction(onKeyUp)) onKeyUp(e);
          customOnKeyUp(e);
        }
      : onKeyUp,
  };
};

export default applyCustomFieldActions;
