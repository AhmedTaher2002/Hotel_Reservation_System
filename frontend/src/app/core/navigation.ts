export interface NavLink { path: string; label: string; icon: string; staffOnly?: boolean; adminOnly?: boolean }
export interface NavGroup { label: string; icon: string; links: NavLink[] }

export const navigation: NavGroup[] = [
  {
    label: 'Front desk',
    icon: 'fa-bell-concierge',
    links: [
      { path: '/', label: 'Overview', icon: 'fa-gauge-high' },
      { path: '/reservations', label: 'Reservations', icon: 'fa-calendar-check' },
      { path: '/feedback', label: 'Reviews', icon: 'fa-comment-dots', staffOnly: true },
    ],
  },
  {
    label: 'Hotel',
    icon: 'fa-hotel',
    links: [
      { path: '/rooms', label: 'Rooms', icon: 'fa-bed' },
      { path: '/facilities', label: 'Facilities', icon: 'fa-wifi' },
      { path: '/offers', label: 'Offers', icon: 'fa-tags' },
    ],
  },
];
