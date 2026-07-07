type AppLogoProps = {
  height?: number;
  width?: number;
};

const AppLogo = ({ height = 26, width = 26 }: AppLogoProps) => {
  return (
    <svg
      width={width}
      height={height}
      viewBox="0 0 24 24"
      fill="none"
      aria-hidden="true"
    >
      <circle
        cx="12"
        cy="12"
        r="10"
        stroke="#1565c0"
        strokeWidth="1.75"
      />
      <path
        d="M2 12h20M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"
        stroke="#1565c0"
        strokeWidth="1.75"
        strokeLinecap="round"
      />
    </svg>
  );
};

export default AppLogo;
