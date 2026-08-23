type InputLabelProps = {
  label: string;
  fieldId: string;
  isRequired?: boolean;
};

const InputLabel = ({
  fieldId,
  label,
  isRequired = false,
}: InputLabelProps) => {
  return (
    <div className="flex items-center">
      <label className="input-label" htmlFor={fieldId}>
        {label}
      </label>
      {isRequired && (
        <span className="text-error-base text-sm">*</span>
      )}
    </div>
  );
};

export default InputLabel;
