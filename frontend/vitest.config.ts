import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    globals: true,
    environment: 'jsdom',
    include: ['src/**/*.spec.ts'],
    // Exclude Angular component specs that need the template compiler; this repo's
    // tests target pure logic (see core/util/*.spec.ts). Add @analogjs/vitest-angular
    // if you later want to test components with templates.
  },
});
