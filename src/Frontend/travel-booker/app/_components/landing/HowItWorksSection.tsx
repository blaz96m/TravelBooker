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

type Step = { number: string; title: string; body: string };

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

const HowItWorksSection = () => {
  return (
    <section id="how-it-works" className="py-24 bg-slate-50">
      <div className="max-w-6xl mx-auto px-8">
        <div className="how-it-works-split">
          <div className="how-it-works-panel">
            <h2 className="how-it-works-panel__heading">For renters</h2>
            <StepList steps={renterSteps} />
          </div>
          <div className="how-it-works-panel">
            <h2 className="how-it-works-panel__heading">For listers</h2>
            <StepList steps={listerSteps} />
          </div>
        </div>
      </div>
    </section>
  );
};

export default HowItWorksSection;
