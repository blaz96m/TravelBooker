import Link from 'next/link';

const CheckIcon = () => (
  <svg width="12" height="12" viewBox="0 0 12 12" fill="none" aria-hidden="true">
    <path d="M2 6l3 3 5-5" stroke="currentColor" strokeWidth="1.75" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

const renterSteps = [
  {
    number: '1',
    title: 'Search your destination',
    body: 'Enter where you want to go and when. We surface the best-matched properties instantly.',
  },
  {
    number: '2',
    title: 'Browse & compare',
    body: 'Filter by property type, price, and amenities. Read verified guest reviews before you decide.',
  },
  {
    number: '3',
    title: 'Book in seconds',
    body: 'No account needed. Reserve your stay with a few clicks and receive instant confirmation.',
  },
];

const listerSteps = [
  {
    number: '1',
    title: 'Create a lister account',
    body: 'Sign up to unlock your property dashboard and all listing tools.',
  },
  {
    number: '2',
    title: 'Publish your property',
    body: 'Add photos, write a description, and set your pricing and availability.',
  },
  {
    number: '3',
    title: 'Manage & earn',
    body: 'Accept bookings, message guests, and track your payouts — all in one place.',
  },
];

const renterPerks = [
  { label: 'Saved wishlists' },
  { label: 'Full booking history' },
  { label: 'Member discounts', soon: true },
  { label: 'Priority support', soon: true },
];

const listerPerks = [
  { label: 'Unlimited property listings' },
  { label: 'Availability & booking management' },
  { label: 'Payout tracking' },
  { label: 'Verified host badge' },
];

type Step = { number: string; title: string; body: string };
type Perk = { label: string; soon?: boolean };

const StepList = ({ steps }: { steps: Step[] }) => (
  <ol className="how-steps">
    {steps.map((step, i) => (
      <li key={step.number} className="how-step">
        <div className="how-step__track">
          <div className="how-step__number">{step.number}</div>
          {i < steps.length - 1 && <div className="how-step__connector" />}
        </div>
        <div className="how-step__content">
          <h3 className="how-step__title">{step.title}</h3>
          <p className="how-step__body">{step.body}</p>
        </div>
      </li>
    ))}
  </ol>
);

const PerkList = ({ perks }: { perks: Perk[] }) => (
  <ul className="accounts-panel__perks">
    {perks.map((perk) => (
      <li key={perk.label} className="accounts-panel__perk">
        <span className="accounts-panel__perk-icon">
          <CheckIcon />
        </span>
        {perk.label}
        {perk.soon && <span className="accounts-panel__perk-tag">Soon</span>}
      </li>
    ))}
  </ul>
);

const AccountTypesSection = () => {
  return (
    <section>
      <div className="py-16 bg-slate-50 text-center">
        <span className="text-xs font-semibold tracking-widest uppercase text-primary block mb-3">
          Simple by design
        </span>
        <h2 className="text-[clamp(1.75rem,3vw,2.75rem)] font-bold text-navy leading-tight mb-4">
          How Travel Booker works
        </h2>
        <p className="text-base text-muted max-w-lg mx-auto leading-relaxed">Two paths, both straightforward.</p>
      </div>
      <div className="accounts-split">
        <div className="accounts-panel accounts-panel--light">
          <h2 className="accounts-panel__role-heading">For renters</h2>
          <StepList steps={renterSteps} />
          <hr className="accounts-panel__divider" />
          <p className="accounts-panel__body">
            No account needed to start. Create a free renter account when you&apos;re ready — it unlocks perks as we
            grow.
          </p>
          <PerkList perks={renterPerks} />
          <div className="accounts-panel__actions">
            <Link href="/register" className="btn btn--primary">
              Create renter account
            </Link>
            <Link href="/" className="btn btn--text">
              Browse as guest &rarr;
            </Link>
          </div>
        </div>

        <div className="accounts-panel accounts-panel--dark">
          <h2 className="accounts-panel__role-heading">For listers</h2>
          <StepList steps={listerSteps} />
          <hr className="accounts-panel__divider accounts-panel__divider--dark" />
          <p className="accounts-panel__body">
            A lister account is required to publish properties, manage bookings, and track payouts.
          </p>
          <PerkList perks={listerPerks} />
          <div className="accounts-panel__actions">
            <Link href="/register" className="btn btn--white btn--lg">
              Create lister account
            </Link>
          </div>
        </div>
      </div>
    </section>
  );
};

export default AccountTypesSection;
