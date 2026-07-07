const accommodations = [
  {
    type: 'Hotels',
    title: 'Hotels',
    count: '2,400+ properties',
    body: 'From boutique city stays to world-class resorts — curated for quality, verified by guests.',
    gradient: 'linear-gradient(155deg, #1e3a8a 0%, #1d4ed8 50%, #38bdf8 100%)',
  },
  {
    type: 'Apartments',
    title: 'Apartments',
    count: '5,100+ properties',
    body: 'Feel at home anywhere. Fully equipped apartments for short breaks and extended stays alike.',
    gradient: 'linear-gradient(155deg, #064e3b 0%, #059669 55%, #34d399 100%)',
  },
  {
    type: 'Houses & Villas',
    title: 'Houses & Villas',
    count: '2,700+ properties',
    body: 'Space, privacy, and character. Entire homes for families, groups, or those who simply want more.',
    gradient: 'linear-gradient(155deg, #7c2d12 0%, #c2410c 45%, #fb923c 100%)',
  },
];

const FeaturesSection = () => {
  return (
    <section className="py-24 bg-white">
      <div className="max-w-6xl mx-auto px-8">
        <div className="mb-14">
          <span className="text-xs font-semibold tracking-widest uppercase text-blue-700 block mb-3">
            Every kind of stay
          </span>
          <div className="flex items-end justify-between gap-8">
            <h2 className="text-[clamp(1.75rem,3vw,2.75rem)] font-bold text-blue-950 leading-tight m-0">
              Find your kind of stay.
            </h2>
            <p className="text-sm text-gray-500 max-w-xs leading-relaxed shrink-0 max-md:hidden">
              Hotels, apartments, houses, and villas — one platform, every preference.
            </p>
          </div>
        </div>

        <div className="grid grid-cols-3 gap-6 max-md:grid-cols-1">
          {accommodations.map((acc) => (
            <div key={acc.type} className="accommodation-card">
              <div
                className="accommodation-card__image"
                style={{ background: acc.gradient }}
              >
                <span className="accommodation-card__badge">{acc.type}</span>
              </div>
              <div className="accommodation-card__content">
                <h3 className="accommodation-card__title">{acc.title}</h3>
                <p className="accommodation-card__count">{acc.count}</p>
                <p className="accommodation-card__body">{acc.body}</p>
                <a href="#" className="accommodation-card__link">
                  Browse {acc.title}
                  <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                    <path d="M8.59 16.59L13.17 12 8.59 7.41 10 6l6 6-6 6-1.41-1.41z" />
                  </svg>
                </a>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default FeaturesSection;
