// Runtime configuration for local development and the production (API-backed) build.
// The `demo` build configuration replaces this file with environment.demo.ts, which
// turns on the in-app mock API and hash routing for static hosting.
export const environment = {
  demo: false,
  version: '1.0.0-dev',
  features: {
    enableRealtime: true,
  },
};
