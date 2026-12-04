import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  // The backend only accepts the client apps listed in its appsettings.json, so the port must not change.
  server: { port: 5174, strictPort: true },
})
