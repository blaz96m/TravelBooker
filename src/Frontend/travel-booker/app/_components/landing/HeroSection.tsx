const categories = [
  {
    label: 'Hotels',
    count: '2,400+',
    icon: (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
        <path d="M7 13c1.66 0 3-1.34 3-3S8.66 7 7 7s-3 1.34-3 3 1.34 3 3 3zm12-6h-8v7H3V5H1v15h2v-3h18v3h2v-9c0-2.21-1.79-4-4-4z" />
      </svg>
    ),
  },
  {
    label: 'Apartments',
    count: '5,100+',
    icon: (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
        <path d="M17 11V3H7v4H3v14h8v-4h2v4h8V11h-4zm-10 4H5v-2h2v2zm0-4H5v-2h2v2zm0-4H5V5h2v2zm4 8H9v-2h2v2zm0-4H9v-2h2v2zm0-4H9V5h2v2zm4 8h-2v-2h2v2zm0-4h-2v-2h2v2zm0-4h-2V5h2v2zm4 12h-2v-2h2v2zm0-4h-2v-2h2v2z" />
      </svg>
    ),
  },
  {
    label: 'Houses',
    count: '1,800+',
    icon: (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
        <path d="M10 20v-6h4v6h5v-8h3L12 3 2 12h3v8z" />
      </svg>
    ),
  },
  {
    label: 'Villas',
    count: '940+',
    icon: (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
        <path d="M12 3L2 12h3v9h6v-5h2v5h6v-9h3L12 3zm0 12.5c-.83 0-1.5-.67-1.5-1.5s.67-1.5 1.5-1.5 1.5.67 1.5 1.5-.67 1.5-1.5 1.5z" />
      </svg>
    ),
  },
];

const HeroSection = () => {
  return (
    <section className="hero">
      <div className="hero__split">
        {/* Left — display type + search */}
        <div className="hero__left">
          <p className="hero__eyebrow">Premium stays &middot; Worldwide</p>

          <div className="hero__display">
            <span className="hero__display-line">WHERE</span>
            <span className="hero__display-line">WILL YOU</span>
            <span className="hero__display-line hero__display-line--accent">STAY?</span>
          </div>

          <div className="hero__search-bar flex">
            <div className="hero__search-field flex-[2]">
              <span className="hero__search-label">Destination</span>
              <input className="hero__search-input" type="text" placeholder="City, region, landmark…" />
            </div>
            <div className="hero__search-field flex-1">
              <span className="hero__search-label">Check in</span>
              <input className="hero__search-input" type="date" />
            </div>
            <div className="hero__search-field flex-1">
              <span className="hero__search-label">Check out</span>
              <input className="hero__search-input" type="date" />
            </div>
            <button type="button" className="hero__search-btn">
              <svg width="17" height="17" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M15.5 14h-.79l-.28-.27A6.471 6.471 0 0 0 16 9.5 6.5 6.5 0 1 0 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z" />
              </svg>
              Search
            </button>
          </div>

          <p className="text-sm text-gray-400">
            Over{' '}
            <strong className="text-blue-950 font-semibold">9,300+</strong> properties
            across{' '}
            <strong className="text-blue-950 font-semibold">120+</strong> countries
          </p>
        </div>

        {/* Right — photo mosaic */}
        <div className="hero__mosaic">
          <div className="hero__mosaic-cell hero__mosaic-cell--1">
            <span className="hero__mosaic-label">Santorini, Greece</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--2">
            <span className="hero__mosaic-label">Amalfi Coast, Italy</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--3">
            <span className="hero__mosaic-label">Bali, Indonesia</span>
          </div>
          <div className="hero__mosaic-cell hero__mosaic-cell--4">
            <span className="hero__mosaic-label">Dubrovnik, Croatia</span>
          </div>
        </div>
      </div>

      {/* Bottom — property type strip */}
      <div className="hero__categories">
        {categories.map((cat) => (
          <a key={cat.label} href="#" className="category-tile">
            <span className="category-tile__icon">{cat.icon}</span>
            <span className="category-tile__count">{cat.count}</span>
            <span className="category-tile__label">{cat.label}</span>
          </a>
        ))}
      </div>
    </section>
  );
};

export default HeroSection;
