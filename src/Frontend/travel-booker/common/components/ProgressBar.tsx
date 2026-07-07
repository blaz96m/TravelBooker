import '@/common/styling/progress-bar.css';
import cn from '@/common/utils/cn';
import { isFunction } from 'lodash-es';

type PorogressBarProps = {
  percentCompleted: number | (() => number);
  color?: string;
  containerClassName?: string;
  heightInPx?: number;
};

const ProgressBar = ({
  percentCompleted,
  color = 'var(--color-success-base)',
  containerClassName = '',
  heightInPx = 10,
}: PorogressBarProps) => {
  const containerClassNames = cn(
    'progress-container',
    containerClassName,
  );

  return (
    <div
      className={containerClassNames}
      style={{ height: `${heightInPx}px` }}
    >
      <div
        className="progress-bar"
        style={{
          ['--progress-color' as string]: color,
          width: `${isFunction(percentCompleted) ? percentCompleted() : percentCompleted}%`,
        }}
      ></div>
    </div>
  );
};

export default ProgressBar;
