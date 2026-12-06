// Static-demo runtime configuration (fileReplacement target for environment.ts in the
// `demo` Angular build). GitHub Pages cannot run the .NET API, PostgreSQL or SignalR, so
// every HTTP call is answered by the in-app demo interceptor and the router switches to
// hash-location URLs (Pages cannot rewrite deep paths to index.html).
export const environment = {
  demo: true,
  version: '1.0.0-demo',
  features: {
    enableRealtime: false,
  },
};
