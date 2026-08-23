import RadioInput from '@/common/components/input/RadioInput';
import '@/common/styling/input.css';
import { RadioInputOptions } from '@/common/types/input/RadioInputTypes';
import { map } from 'lodash-es';
import { useTranslations } from 'next-intl';
import { ComponentPropsWithRef } from 'react';

interface RadioInputGroupProps extends ComponentPropsWithRef<'input'> {
  radioOptions: RadioInputOptions[];
}

const RadioInputGroupList = ({
  radioOptions,
  ...fieldProps
}: RadioInputGroupProps) => {
  const t = useTranslations();
  return (
    <div className="radio-switch-group">
      {map(radioOptions, (element) => {
        const { value, id, label } = element;

        const elementId = id || value;
        return (
          <RadioInput
            {...fieldProps}
            id={elementId}
            label={t(label)}
            value={value}
            key={elementId}
          />
        );
      })}
    </div>
  );
};

export default RadioInputGroupList;
