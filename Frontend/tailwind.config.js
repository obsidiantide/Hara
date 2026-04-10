/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        hbg: '#0d1117',
        surface: '#161b22',
        hborder: '#30363d',
        htext: '#c9d1d9',
        muted: '#8b949e',
        accent: '#58a6ff',
      },
      fontFamily: {
        mono: ['"JetBrains Mono"', '"Fira Code"', 'monospace'],
      },
    },
  },
  plugins: [],
}
