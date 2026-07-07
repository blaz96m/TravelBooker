type FloatingInputLabelProps = {
  label: string;
  fieldId: string;
  isRequired?: boolean;
};

const FloatingInputLabel = ({
  fieldId,
  label,
  isRequired = false,
}: FloatingInputLabelProps) => {
  return (
    <label className="input-label" htmlFor={fieldId}>
      {label}
      {isRequired && (
        <span className="input-label__required">*</span>
      )}
    </label>
  );
};

export default FloatingInputLabel;
