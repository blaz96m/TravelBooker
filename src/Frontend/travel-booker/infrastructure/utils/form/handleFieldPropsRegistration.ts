import {
  FieldValues,
  Path,
  UseFormRegister,
  UseFormTrigger,
} from 'react-hook-form';
import {
  FormFieldsConfiguration,
  FormValidationType,
  ResolvedFieldProps,
} from '../../../common/types/FormHook';
import { each } from 'lodash-es';
import generateFieldPropsFromConfiguration from '@/infrastructure/utils/form/generateFieldPropsFromConfiguration';
import generateFieldAttributesFromConfiguration from '@/infrastructure/utils/form/generateFieldAttributesFromConfiguration';
const handleFieldPropsRegistration = <
  TFieldValues extends FieldValues,
>(
  fieldsConfig: FormFieldsConfiguration<TFieldValues>,
  trigger: UseFormTrigger<TFieldValues>,
  register: UseFormRegister<TFieldValues>,
  formValidationType: FormValidationType,
  fieldsDisabled?: boolean,
  t: (key: string) => string = (key) => key,
) => {
  const fieldPropKeys = Object.keys(fieldsConfig);
  const resolvedFieldProps = {} as ResolvedFieldProps<TFieldValues>;
  each(fieldPropKeys, (key) => {
    const fieldKey = key as Path<TFieldValues>;
    const fieldConfig = fieldsConfig[fieldKey];
    const fieldConfigAttributes =
      generateFieldAttributesFromConfiguration(fieldKey, fieldConfig, t);
    const fieldRegistrationProps = register(fieldKey, {
      disabled: fieldsDisabled,
    });

    resolvedFieldProps[fieldKey] = {
      ...fieldRegistrationProps,
      ...fieldConfigAttributes,
    };

    generateFieldPropsFromConfiguration(
      key,
      fieldConfig,
      resolvedFieldProps,
      trigger,
      formValidationType,
    );
  });
  return resolvedFieldProps;
};

export default handleFieldPropsRegistration;
