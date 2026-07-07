import { ResolvedFieldProps } from '@/common/types/FormHook';
import { FieldValues, UseFormTrigger } from 'react-hook-form';
import { FormValidationType } from '../../../common/types/FormHook';
import generateFieldSpecificValidationActions from '@/infrastructure/utils/form/generateFieldValidatorFunctions';
import { FieldConfiguration } from '@/common/types/formConfiguration';

const generateFieldPropsFromConfiguration = <
  TFieldValues extends FieldValues,
>(
  fieldKey: keyof TFieldValues,
  fieldConfig: FieldConfiguration,
  fieldProps: ResolvedFieldProps<TFieldValues>,
  trigger: UseFormTrigger<TFieldValues>,
  formValidationType: FormValidationType,
) => {
  const fieldValidationType = fieldConfig.validationType;
  if (
    fieldValidationType != 'none' &&
    fieldValidationType != formValidationType
  ) {
    generateFieldSpecificValidationActions(
      fieldConfig,
      trigger,
      fieldProps,
      fieldKey,
    );
  }
  return fieldProps;
};

export default generateFieldPropsFromConfiguration;
