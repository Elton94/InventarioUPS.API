import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Proxy local para acceder a la API sin redirecciones HTTP ni CORS.
// secure: false acepta el certificado de desarrollo solo en este proxy.
// Los mismos encabezados de seguridad que envía la API.
const securityHeaders = {
  'X-Content-Type-Options': 'nosniff',
  'X-Frame-Options': 'DENY',
  'Referrer-Policy': 'strict-origin-when-cross-origin',
  'Content-Security-Policy': "frame-ancestors 'none'; object-src 'none'; base-uri 'self'",
}

const apiProxy = {
  '/api': {
    target: 'https://localhost:7295',
    changeOrigin: true,
    secure: false,
  },
}

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: false,
    proxy: apiProxy,
    headers: securityHeaders,
  },
  preview: {
    proxy: apiProxy,
    headers: securityHeaders,
  },
})
