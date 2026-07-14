import { Building2, Castle, Home, Hotel, LucideIcon } from 'lucide-react';

export type Category = {
  label: string;
  icon: LucideIcon;
};

export const categories: Category[] = [
  { label: 'HOTELS', icon: Hotel },
  { label: 'APARTMENTS', icon: Building2 },
  { label: 'HOUSES', icon: Home },
  { label: 'VILLAS', icon: Castle },
];
