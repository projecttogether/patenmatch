const request = require('supertest');
const config = require('../config');

describe('MatchQuery V1 API', () => {
  it('should return successfully with postal address', async () => {
    const response = await request(config.API_URL).post('/v1/match_query?redirect_url=http://example.com').send({
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'test@example.com',
      postal_address: '23564',
      target_group: 0,
      integration_name: 'integration-tests',
      integration_url: 'https://test.tld',
      accept_privacy_policy: true
    });
    expect(response.statusCode).toBe(200);
  });

  it('should return successfully with geo position', async () => {
    const response = await request(config.API_URL).post('/v1/match_query?redirect_url=http://example.com').send({
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'test@example.com',
      geo_position: {
        latitude: 0.0,
        longitude: 10.0,
      },
      target_group: 0,
      integration_name: 'integration-tests',
      integration_url: 'https://test.tld',
      accept_privacy_policy: true
    });
    expect(response.statusCode).toBe(200);
  });

  it('should reject not accepted privacy policies with HTTP 400', async () => {
    const response = await request(config.API_URL).post('/v1/match_query?redirect_url=http://example.com').send({
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'test@example.com',
      postal_address: '23564',
      target_group: 0,
      integration_name: 'integration-tests',
      integration_url: 'https://test.tld',
      accept_privacy_policy: false
    });
    expect(response.statusCode).toBe(400);
  });
});
