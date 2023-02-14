const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('Locals search endpoint', () => {
  let organization;

  beforeAll(async () => {
    organization = await helper.createOrganization('Locals Org', 'test-org@example.com', '23564', 100, 5, [0, 1]);
    expect(organization).toHaveProperty('id');
  });


  afterAll(async () => {
    await helper.deleteOrganization(organization);
  });

  it('should find an organization without a target groups filter', async () => {
    const response = await request(config.API_URL).get('/v1/locals/match_results?zip_code=23564');
    expect(response.statusCode).toBe(200);
    expect(response.body.some(org => org.id === organization.id)).toBeTruthy();
  });

  it('should find an organization with a matching target groups filter', async () => {
    const response = await request(config.API_URL).get('/v1/locals/match_results?zip_code=23564&target_group=1&target_group=3');
    expect(response.statusCode).toBe(200);
    expect(response.body.some(org => org.id === organization.id)).toBeTruthy();
  });

  it('should not find an organization with a non-matching target groups filter', async () => {
    const response = await request(config.API_URL).get('/v1/locals/match_results?zip_code=23564&target_group=3&target_group=4');
    expect(response.statusCode).toBe(200);
    expect(response.body.some(org => org.id === organization.id)).toBeFalsy();
  });

  it('should contain properties used by the user frontend', async () => {
    const response = await request(config.API_URL).get('/v1/locals/match_results?zip_code=23564');
    expect(response.statusCode).toBe(200);
    const organization = response.body[0];
    expect(typeof organization).toBe('object');

    expect(organization.id).toBeDefined();
    expect(organization.name).toBeDefined();
    expect(organization.target_groups).toBeDefined();
    expect(organization.logo_url).toBeDefined();
    expect(organization.website_url).toBeDefined();
    expect(organization.info_text).toBeDefined();
  });
});
