import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  plugins: [react()],
  server: {
    // If 5173 is taken, fail instead of silently using another port.
    strictPort: true,
    // The browser calls the dev server, which forwards API calls. No CORS needed.
    proxy: {
      '/health': 'http://localhost:5080',
    },
  },
  test: {
    environment: 'jsdom',
  },
})
