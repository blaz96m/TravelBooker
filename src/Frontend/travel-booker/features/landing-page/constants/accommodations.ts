export type AccommodationKey = 'HOTELS' | 'APARTMENTS' | 'HOUSES_AND_VILLAS';

export type Accommodation = {
  type: AccommodationKey;
  gradient: string;
};

export const accommodations: Accommodation[] = [
  {
    type: 'HOTELS',
    gradient: 'linear-gradient(155deg, #1e3a8a 0%, #1d4ed8 50%, #38bdf8 100%)',
  },
  {
    type: 'APARTMENTS',
    gradient: 'linear-gradient(155deg, #064e3b 0%, #059669 55%, #34d399 100%)',
  },
  {
    type: 'HOUSES_AND_VILLAS',
    gradient: 'linear-gradient(155deg, #7c2d12 0%, #c2410c 45%, #fb923c 100%)',
  },
];
