const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('Organization V1 API', () => {
  it('should return HTTP 401 (unauthorized) if not authenticated', async () => {
    const responseCreate = await request(config.API_URL).post('/v1/organization').send({});
    expect(responseCreate.statusCode).toBe(401);

    const responseFindAll = await request(config.API_URL).get('/v1/organization');
    expect(responseFindAll.statusCode).toBe(401);

    const responseFindById = await request(config.API_URL).get('/v1/organization/8ab1de8e-c259-4c14-b2d8-e94e02404b70');
    expect(responseFindById.statusCode).toBe(401);

    const responseDelete = await request(config.API_URL).delete('/v1/organization/8ab1de8e-c259-4c14-b2d8-e94e02404b70');
    expect(responseDelete.statusCode).toBe(401);
  });

  it('should return the organization list for privacy policy purposes with only the name', async () => {
    // Given an organization database with the given set
    const organization = await helper.createOrganization('Test Org', 'test-org@example.com', '23564', 100, 5, [0, 1]);

    // When the organization privacy policy list is queried
    const response = await request(config.API_URL).get('/v1/organization/for_privacy_policy');

    // Then there should be an organization with the name and only the name
    expect(response.statusCode).toBe(200);
    expect(response.body).toEqual(expect.arrayContaining([{ name: 'Test Org' }]));

    await helper.deleteOrganization(organization);
  });
});
