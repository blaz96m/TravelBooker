import { isFunction } from 'lodash-es';
import { useEffect, useRef, useState } from 'react';

type TimerType = 'seconds' | 'minutes' | 'hours';

type UseTimerProps = {
  timerType?: TimerType;
  initialValue?: number;
  onDispose?: (remainingTime: number) => void;
  onChange?: (timer: number) => void;
};

const useTimer = (
  {
    timerType = 'seconds',
    initialValue = 0,
    onDispose,
    onChange,
  }: UseTimerProps = {
    timerType: 'seconds',
    initialValue: 0,
  },
) => {
  const [timer, setTimer] = useState(initialValue);
  const timerRef = useRef(initialValue);

  const isTimerActive = timer > 0;

  const getIntervalDurationInMs = () => {
    switch (timerType) {
      case 'seconds':
        return 1000;
      case 'minutes':
        return 60000;
      case 'hours':
        return 3600000;
    }
  };

  useEffect(() => {
    if (!isTimerActive) return;

    const intervalId = setInterval(() => {
      setTimer((prev) => prev - 1);
    }, getIntervalDurationInMs());

    return () => {
      clearInterval(intervalId);
      if (isFunction(onDispose)) onDispose(timerRef.current);
    };
  }, [isTimerActive]);

  useEffect(() => {
    timerRef.current = timer;
    if (isFunction(onChange)) onChange(timer);
  }, [timer, onChange]);

  return {
    timer,
    isTimerActive,
    setTimer,
  };
};

export default useTimer;
