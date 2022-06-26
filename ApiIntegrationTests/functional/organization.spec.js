const request = require('supertest');
const config = require('../config');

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
});
