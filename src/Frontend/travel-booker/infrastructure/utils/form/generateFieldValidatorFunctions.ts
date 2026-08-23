import { InputFieldConfiguration } from '@/common/types/form/FormConfigurationTypes';
import { ResolvedFieldProps } from '@/common/types/form/FormHookTypes';
import { isFunction } from 'lodash-es';
import { FieldValues, Path, UseFormTrigger } from 'react-hook-form';

const generateFieldSpecificValidationActions = <
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
>(
  field: InputFieldConfiguration,
  trigger: UseFormTrigger<TFieldValues>,
  fieldProps: TFieldProps[Path<TFieldValues>],
): TFieldProps[Path<TFieldValues>] => {
  const validationType = field.validationType;
  const fieldId = field.id;
  if (!fieldId) {
    return fieldProps;
  }

  switch (validationType) {
    case 'onBlur': {
      const originalOnBlur = fieldProps.onBlur;
      return {
        ...fieldProps,
        onBlur: (e: React.FocusEvent<HTMLInputElement>) => {
          if (isFunction(originalOnBlur)) {
            originalOnBlur(e);
          }
          trigger(fieldId as Path<TFieldValues>);
        },
      };
    }
    case 'onChange': {
      const originalOnChange = fieldProps.onChange;
      return {
        ...fieldProps,
        onChange: (e: React.ChangeEvent<HTMLInputElement>) => {
          if (isFunction(originalOnChange)) {
            originalOnChange(e);
          }
          trigger(fieldId as Path<TFieldValues>);
        },
      };
    }
    default:
      return fieldProps;
  }
};

export default generateFieldSpecificValidationActions;
