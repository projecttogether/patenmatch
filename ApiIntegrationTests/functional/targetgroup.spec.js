const request = require('supertest');
const config = require('../config');

const endpoint = '/v1/target_group';

describe('TargetGroup V1 API', () => {
  it('should return valid target groups without a language', async () => {
    const response = await request(config.API_URL).get(endpoint);
    expect(response.statusCode).toBe(200);
    expect(Array.isArray(response.body)).toBeTruthy();

    for (const item of response.body) {
      expect(item).toHaveProperty('id');
      expect(item).toHaveProperty('name');
      expect(item).toHaveProperty('description');
    }
  });

  it('should return success with language=de', async () => {
    const response = await request(config.API_URL).get(endpoint)
      .query({ language: 'de' });
    expect(response.statusCode).toBe(200);
  });
});
