import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// The API base URL can be overridden for custom setups; by default the dev server
// proxies to the API started with `dotnet run --project src/Web`.
const target =
  process.env['VITE_API_URL'] ||
  process.env['services__webapi__https__0'] ||
  process.env['services__webapi__http__0'] ||
  'http://localhost:5192';

const port = parseInt(process.env.PORT ?? '', 10) || 5173;

const proxyOptions = { target, secure: false, changeOrigin: true };

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port,
    proxy: {
      '/api': proxyOptions,
      '/openapi': proxyOptions,
      '/scalar': proxyOptions,
    },
  },
  build: {
    outDir: 'build',
  },
});
