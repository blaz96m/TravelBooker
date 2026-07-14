export type FooterLink = { label: string; href: string };
export type FooterSection = { heading: string; links: FooterLink[] };
export type SocialLink = { label: string; href: string };

export const footerSections: FooterSection[] = [
  {
    heading: 'COMPANY',
    links: [
      { label: 'ABOUT_US', href: '#' },
      { label: 'CAREERS', href: '#' },
      { label: 'PRESS', href: '#' },
      { label: 'BLOG', href: '#' },
    ],
  },
  {
    heading: 'SUPPORT',
    links: [
      { label: 'HELP_CENTER', href: '#' },
      { label: 'CONTACT_US', href: '#' },
      { label: 'PRIVACY_POLICY', href: '#' },
      { label: 'TERMS_OF_SERVICE', href: '#' },
    ],
  },
];

export const socialLinks: SocialLink[] = [
  { label: 'TWITTER', href: '#' },
  { label: 'INSTAGRAM', href: '#' },
  { label: 'LINKEDIN', href: '#' },
];
