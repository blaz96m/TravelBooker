import { FormFieldTypes } from '@/common/enums/formFieldTypes';
import {
  FiledConfiguration,
  InputFieldConfiguration,
  RadioGroupInputFieldConfiguration,
} from '@/common/types/form/FormConfigurationTypes';
import {
  FormInputFieldProps,
  FormRadioInputGroupFieldProps,
} from '@/common/types/form/FormFieldTypes';
import { FieldValues, Path } from 'react-hook-form';

const generateFieldAttributesFromConfiguration = (
  fieldConfig: FiledConfiguration,
  t: (key: string) => string,
) => {
  const fieldType = fieldConfig.type;
  if (fieldType === FormFieldTypes.RadioGroup) {
    const fieldProps = {} as FormRadioInputGroupFieldProps;
    const inputConfig =
      fieldConfig as RadioGroupInputFieldConfiguration;

    fieldProps.label = fieldConfig.label
      ? t(fieldConfig.label)
      : fieldConfig.label;
    fieldProps.isRequired = fieldConfig.constraints?.isRequired;
    fieldProps.radioOptions = inputConfig.radioOptions;
    return fieldProps;
  } else {
    const fieldProps = {} as FormInputFieldProps;
    const inputConfig = fieldConfig as InputFieldConfiguration;
    fieldProps.placeholder = inputConfig.placeholder;
    fieldProps.id = inputConfig.id;
    fieldProps.showErrorOnBlur = inputConfig.showErrorOnBlur;
    fieldProps.validationType = inputConfig.validationType;
    fieldProps.label = fieldConfig.label
      ? t(fieldConfig.label)
      : fieldConfig.label;
    fieldProps.isRequired = fieldConfig.constraints?.isRequired;
    return fieldProps;
  }
};

export default generateFieldAttributesFromConfiguration;
