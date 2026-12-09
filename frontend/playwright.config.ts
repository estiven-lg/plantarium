import { defineConfig, devices } from '@playwright/test';

process.env.DRI_PRIME = '0';
process.env.MESA_LOADER_DRIVER_OVERRIDE = 'iris';

export default defineConfig({
  testDir: './e2e',
  use: {
    // Permite usar rutas relativas como page.goto('/fruits')
    baseURL: 'http://localhost:4200',
    serviceWorkers: 'block',
    trace: 'on-first-retry',
  },
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],
  webServer: {
    command: 'npm run start',
    url: 'http://localhost:4200',
    reuseExistingServer: true,
  },
});