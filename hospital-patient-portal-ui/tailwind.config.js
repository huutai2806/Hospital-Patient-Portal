/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eef7ff',
          100: '#d9ecff',
          500: '#1e88e5',
          600: '#1565c0',
          700: '#0d47a1'
        },
        medical: {
          bg: '#f4f8fc',
          card: '#ffffff',
          border: '#e3edf7'
        }
      },
      boxShadow: {
        card: '0 4px 24px rgba(21, 101, 192, 0.08)'
      }
    }
  },
  plugins: []
};
