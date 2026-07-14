export type Perk = { label: string; soon?: boolean };

export const renterPerks: Perk[] = [
  { label: 'WISHLISTS' },
  { label: 'BOOKING_HISTORY' },
  { label: 'DISCOUNTS', soon: true },
  { label: 'SUPPORT', soon: true },
];

export const listerPerks: Perk[] = [
  { label: 'LISTINGS' },
  { label: 'BOOKING_MANAGEMENT' },
  { label: 'PAYOUT_TRACKING' },
  { label: 'HOST_BADGE' },
];
