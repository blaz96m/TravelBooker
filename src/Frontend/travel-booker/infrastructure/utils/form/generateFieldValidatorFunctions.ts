import { FieldConfiguration } from '@/common/types/formConfiguration';
import { ResolvedFieldProps } from '@/common/types/FormHook';
import { isFunction } from 'lodash-es';
import { FieldValues, Path, UseFormTrigger } from 'react-hook-form';

const generateFieldSpecificValidationActions = <
  TFieldValues extends FieldValues,
>(
  field: FieldConfiguration,
  trigger: UseFormTrigger<TFieldValues>,
  fieldProps: ResolvedFieldProps<TFieldValues>,
  fieldKey: keyof TFieldValues,
) => {
  const validationType = field.validationType;
  const fieldId = field.fieldProps.id;
  const targetFieldProps = fieldProps[fieldKey];
  switch (validationType) {
    case 'onBlur': {
      const originalOnBlur = targetFieldProps.onBlur;
      targetFieldProps.onBlur = (
        e: React.FocusEvent<HTMLInputElement>,
      ) => {
        if (isFunction(originalOnBlur)) {
          originalOnBlur(e);
        }
        trigger(fieldId as Path<TFieldValues>);
      };
      break;
    }
    case 'onChange': {
      const originalOnChange = targetFieldProps.onChange;
      targetFieldProps.onChange = (
        e: React.ChangeEvent<HTMLInputElement>,
      ) => {
        if (isFunction(originalOnChange)) {
          originalOnChange(e);
        }
        trigger(fieldId as Path<TFieldValues>);
      };
    }
  }
};

export default generateFieldSpecificValidationActions;
