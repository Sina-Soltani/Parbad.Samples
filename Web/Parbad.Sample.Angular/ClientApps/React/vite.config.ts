import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  // The backend only accepts the client apps listed in its appsettings.json, so the port must not change.
  server: { port: 5173, strictPort: true },
})
