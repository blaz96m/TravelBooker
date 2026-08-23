import InputErrorMessage from '@/common/components/input/InputErrorMessage';
import InputLabel from '@/common/components/input/InputLabel';
import { FieldValidationType } from '@/common/types/form/FormConfigurationTypes';
import { isEmpty } from 'lodash-es';

type FormElementProps = {
  component: React.ReactNode;
  fieldId: string;
  validationType?: FieldValidationType;
  errorMessage?: string;
  displayErrorMessage?: boolean;
  label?: string;
  hideLabel?: boolean;
  isRequired?: boolean;
  errorClassName?: string;
  labelElement?: React.ReactNode;
};

const FormElement = ({
  component,
  errorMessage,
  label,
  fieldId,
  errorClassName,
  labelElement,
  displayErrorMessage = true,
  hideLabel = false,
  isRequired = false,
}: FormElementProps) => {
  const displayLabel = !isEmpty(label) && !hideLabel;

  return (
    <div className="form-element-container">
      {displayLabel &&
        (labelElement || (
          <InputLabel
            fieldId={fieldId}
            label={label!}
            isRequired={isRequired}
          />
        ))}
      {displayErrorMessage && (
        <InputErrorMessage
          message={errorMessage!}
          className={errorClassName}
        />
      )}
      {component}
    </div>
  );
};

export default FormElement;
