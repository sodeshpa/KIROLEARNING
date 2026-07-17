/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,jsx,ts,tsx}'],
  theme: {
    extend: {
      colors: {
        rag: {
          green:  '#16a34a',
          greenBg: '#dcfce7',
          amber:  '#d97706',
          amberBg: '#fef3c7',
          red:    '#dc2626',
          redBg:  '#fee2e2',
        },
        brand: {
          900: '#0f172a',
          800: '#1e293b',
          700: '#334155',
          600: '#475569',
          100: '#f1f5f9',
          50:  '#f8fafc',
        },
      },
    },
  },
  plugins: [],
}


