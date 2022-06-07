const request = require('supertest');
const config = require('../config');

const endpoint = '/v1/purpose';

describe('Purposes V1 API', () => {
  it('should return valid purposes', async () => {
    const response = await request(config.API_URL).get(endpoint);
    expect(response.statusCode).toBe(200);
    expect(Array.isArray(response.body)).toBeTruthy();

    for (const item of response.body) {
      expect(item).toHaveProperty('id');
      expect(item).toHaveProperty('name');
    }
  });
});
