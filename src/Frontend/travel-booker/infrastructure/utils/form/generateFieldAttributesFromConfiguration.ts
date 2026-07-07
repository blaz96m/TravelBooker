import { FieldConfiguration } from '@/common/types/formConfiguration';
import { FieldProps } from '@/common/types/FormHook';
import { FieldValues, Path } from 'react-hook-form';

const generateFieldAttributesFromConfiguration = <
  TFieldValues extends FieldValues,
>(
  fieldKey: Path<TFieldValues>,
  fieldConfig: FieldConfiguration,
) => {
  const fieldConfigProps = fieldConfig.fieldProps;
  const fieldProps = {} as FieldProps;
  fieldProps.label = fieldConfigProps.label;
  fieldProps.isRequired = fieldConfig.constraints?.isRequired;
  fieldProps.placeholder = fieldConfigProps.placeholder;
  fieldProps.id = fieldConfigProps.id;
  fieldProps.validationType = fieldConfig.validationType;

  return fieldProps;
};

export default generateFieldAttributesFromConfiguration;
