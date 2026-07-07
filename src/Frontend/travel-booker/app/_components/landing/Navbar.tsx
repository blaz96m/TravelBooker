import Link from 'next/link';

const Navbar = () => {
  return (
    <header className="navbar">
      <div className="flex items-center gap-8 max-w-6xl mx-auto px-8 h-16">
        <Link href="/" className="flex items-center gap-2.5 no-underline shrink-0">
          <svg width="26" height="26" viewBox="0 0 24 24" fill="none" aria-hidden="true">
            <circle cx="12" cy="12" r="10" stroke="#1d4ed8" strokeWidth="1.75" />
            <path
              d="M2 12h20M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"
              stroke="#1d4ed8"
              strokeWidth="1.75"
              strokeLinecap="round"
            />
          </svg>
          <span className="text-lg font-bold text-blue-950 tracking-tight">Travel Booker </span>
        </Link>

        <nav className="flex items-center gap-1 flex-1">
          <a className="nav-link" href="#">
            Hotels
          </a>
          <a className="nav-link" href="#">
            Apartments
          </a>
          <a className="nav-link" href="#">
            Houses
          </a>
          <a className="nav-link" href="#">
            Villas
          </a>
        </nav>

        <div className="flex items-center gap-3 shrink-0">
          <Link href="/login" className="btn btn--ghost">
            Sign In
          </Link>
          <Link href="/register" className="btn btn--primary">
            Get Started
          </Link>
        </div>
      </div>
    </header>
  );
};

export default Navbar;
