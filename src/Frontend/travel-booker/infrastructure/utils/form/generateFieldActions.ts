import {
  FieldActions,
  ResolvedFieldProps,
  FormValidationType,
} from '@/common/types/form/FormHookTypes';
import { FieldValues, Path, UseFormTrigger } from 'react-hook-form';
import generateFieldSpecificValidationActions from '@/infrastructure/utils/form/generateFieldValidatorFunctions';
import { InputFieldConfiguration } from '@/common/types/form/FormConfigurationTypes';
import applyCustomFieldActions from '@/infrastructure/utils/form/applyCustomFieldActions';

const generateFieldActions = <
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
>(
  fieldConfig: InputFieldConfiguration,
  fieldProps: TFieldProps[Path<TFieldValues>],
  trigger: UseFormTrigger<TFieldValues>,
  formValidationType: FormValidationType,
  customFieldActions: FieldActions<TFieldValues>[Path<TFieldValues>] | null,
): TFieldProps[Path<TFieldValues>] => {
  const fieldPropsWithCustomActions = applyCustomFieldActions(
    fieldProps,
    customFieldActions,
  );

  const fieldValidationType = fieldConfig.validationType;
  const shouldWireValidationTrigger =
    fieldValidationType &&
    fieldValidationType !== 'none' &&
    fieldValidationType !== formValidationType;

  if (!shouldWireValidationTrigger) {
    return fieldPropsWithCustomActions;
  }

  return generateFieldSpecificValidationActions(
    fieldConfig,
    trigger,
    fieldPropsWithCustomActions,
  );
};

export default generateFieldActions;
