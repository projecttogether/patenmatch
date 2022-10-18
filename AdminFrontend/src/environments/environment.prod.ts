export const environment = {
  production: true,

  API_URL: window.location.host.includes('staging') ? 'https://api.staging.patenmatch.de' : 'https://api.patenmatch.de'
};
