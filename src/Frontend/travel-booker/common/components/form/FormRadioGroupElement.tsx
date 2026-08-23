import FormElement from '@/common/components/form/FormElement';
import RadioInputGroupList from '@/common/components/input/RadioInputGroupList';
import { isEmpty } from 'lodash-es';
import { FormRadioGroupFieldComponentProps } from '@/common/types/form/FormFieldTypes';

const FormRadioGroupElement = ({
  radioOptions,
  errors,
  errorMessage,
  label,
  isRequired,
  hideErrorMessage = false,
  hideLabel = false,
  labelElement,
  ...fieldProps
}: FormRadioGroupFieldComponentProps) => {
  const resolvedErrorMessage = errors?.message ?? errorMessage;

  return (
    <FormElement
      component={
        <RadioInputGroupList
          radioOptions={radioOptions}
          {...fieldProps}
        />
      }
      fieldId={fieldProps.id ?? ''}
      label={label}
      errorMessage={resolvedErrorMessage}
      isRequired={isRequired}
      displayErrorMessage={
        !isEmpty(resolvedErrorMessage) && !hideErrorMessage
      }
      hideLabel={hideLabel}
      labelElement={labelElement}
    />
  );
};

export default FormRadioGroupElement;
