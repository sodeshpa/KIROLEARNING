import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  optimizeDeps: {
    include: ['react-is'],
  },
  build: {
    rollupOptions: {
      // recharts requires react-is at runtime — keep it in the bundle
      external: [],
    },
  },
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5274',
        changeOrigin: true,
      },
    },
  },
})
