const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('Locals workflow', () => {
  let organization;

  const HCAPTCHA_TEST_TOKEN = '10000000-aaaa-bbbb-cccc-000000000001';

  beforeAll(async () => {
    organization = await helper.createOrganization('Locals Org', 'test-org@example.com', '23564', 100, 5, [0, 1]);
    expect(organization).toHaveProperty('id');
  });


  afterAll(async () => {
    await helper.deleteOrganization(organization);
  });

  it('should find an organization and contact it', async () => {
    // Search for organizations
    const searchResponse = await request(config.API_URL).get('/v1/locals/match_results?zip_code=23564');
    expect(searchResponse.statusCode).toBe(200);
    const organization = searchResponse.body[0];
    expect(organization).toBeDefined();

    await helper.clearLastEmails();

    const contactResponse = await request(config.API_URL).post('/v1/locals/contact').send({
      organization_id: organization.id,
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'max@mustermann.org',
      zip_code: 23564,
      spoken_languages: 'Deutsch und Englisch',
      language: 'de',
      target_groups: [0, 3],
      captcha_token: HCAPTCHA_TEST_TOKEN,
    });
    expect(contactResponse.statusCode).toBe(200);

    // Check that there are two emails: one to the user (confirmation mail) and one to the organization
    const emails = await helper.getLastEmails();
    expect(emails.length).toBe(2);
    expect(emails.some(email => email.recipient === 'max@mustermann.org')).toBeTruthy();
    expect(emails.some(email => email.recipient === 'test-org@example.com')).toBeTruthy();
  });
});
