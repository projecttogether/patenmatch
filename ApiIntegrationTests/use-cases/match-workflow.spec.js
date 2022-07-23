const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('Match workflow use case', () => {
  let organization;

  beforeAll(async () => {
    // Given an organization database with the given set
    organization = await helper.createOrganization('Test Org', 'test@example.com', '23564', 100, 5, [0, 1]);
    expect(organization).toHaveProperty('id');
  });

  afterAll(async () => {
    await helper.deleteOrganization(organization);
  });

  it('should run the full workflow successfully with a postal code', async () => {

    // When a match query is sent
    const response = await request(config.API_URL).post('/v1/match_query?redirect_url=https://projecttogether.org').send({
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'test@example.com',
      postal_address: '23564',
      target_group: 0,
      language: 'en',
      integration_name: 'integration-tests',
      integration_url: 'https://test.tld',
      accept_privacy_policy: true
    });
    expect(response.statusCode).toBe(200);

    // Then we expect a confirmation email to be sent to the specified email
    let lastEmail = await helper.getLastEmail();
    expect(lastEmail.type).toBe('confirm-match-query');
    expect(lastEmail.recipient).toBe('test@example.com');

    // When we then confirm the email
    const confirmationLinkFromEmail = lastEmail.data;
    const confirmResponse = await request('').get(confirmationLinkFromEmail);
    expect(confirmResponse.statusCode).toBe(302);
    expect(confirmResponse.get('Location')).toContain('https://projecttogether.org');

    // Then we expect an email to be sent to the matched organization
    lastEmail = await helper.getLastEmail();
    expect(lastEmail.type).toBe('match-result');
    expect(lastEmail.recipient).toBe('test@example.com');

    // When we invoke the email link a second type, we still expect a redirect, but no email
    const confirmResponseNo2 = await request('').get(confirmationLinkFromEmail);
    expect(confirmResponseNo2.statusCode).toBe(302);
    lastEmail = await helper.getLastEmail();
    expect(lastEmail.type).toBeUndefined();
  });

});
