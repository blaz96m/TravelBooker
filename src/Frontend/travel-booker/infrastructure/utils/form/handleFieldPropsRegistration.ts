import {
  FieldValues,
  Path,
  UseFormRegister,
  UseFormTrigger,
} from 'react-hook-form';
import {
  FieldActions,
  FormFieldsConfiguration,
  FormValidationType,
  ResolvedFieldProps,
} from '../../../common/types/form/FormHookTypes';
import { each, isEmpty } from 'lodash-es';
import generateFieldActions from '@/infrastructure/utils/form/generateFieldActions';
import generateFieldAttributesFromConfiguration from '@/infrastructure/utils/form/generateFieldAttributesFromConfiguration';
import { InputFieldConfiguration } from '@/common/types/form/FormConfigurationTypes';
import { FormFieldTypes } from '@/common/enums/formFieldTypes';
const handleFieldPropsRegistration = <
  TFieldValues extends FieldValues,
  TFieldProps extends ResolvedFieldProps<TFieldValues>,
>(
  fieldsConfig: FormFieldsConfiguration<TFieldValues>,
  trigger: UseFormTrigger<TFieldValues>,
  register: UseFormRegister<TFieldValues>,
  formValidationType: FormValidationType,
  t: (key: string) => string = (key) => key,
  fieldsDisabled?: boolean,
  fieldActions?: FieldActions<TFieldValues>,
): TFieldProps => {
  const fieldPropKeys = Object.keys(fieldsConfig);
  const resolvedFieldProps = {} as TFieldProps;
  each(fieldPropKeys, (key) => {
    const fieldKey = key as Path<TFieldValues>;
    const fieldConfig = fieldsConfig[fieldKey];
    const fieldConfigAttributes =
      generateFieldAttributesFromConfiguration(fieldConfig, t);
    const fieldRegistrationProps = register(fieldKey, {
      disabled: fieldsDisabled,
    });

    const baseFieldProps = {
      ...fieldRegistrationProps,
      ...fieldConfigAttributes,
    } as TFieldProps[Path<TFieldValues>];

    const customFieldActions = !isEmpty(fieldActions)
      ? fieldActions[fieldKey]
      : null;

    resolvedFieldProps[fieldKey] = generateFieldActions(
      fieldConfig as InputFieldConfiguration,
      baseFieldProps,
      trigger,
      formValidationType,
      customFieldActions,
    );
  });
  return resolvedFieldProps;
};

export default handleFieldPropsRegistration;
