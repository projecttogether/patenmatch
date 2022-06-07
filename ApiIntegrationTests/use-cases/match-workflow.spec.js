const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('Match workflow use case', () => {

  it('should run the full workflow successfully with a postal code', async () => {
    // Given an organization database with the given set
    // TODO

    // When a match query is sent
    const response = await request(config.API_URL).post('/v1/matchquery').send({
      first_name: 'Max',
      last_name: 'Mustermann',
      email: 'test@example.com',
      address: '23564',
      purpose: 0,
    });
    expect(response.statusCode).toBe(200);

    // Then we expect a confirmation email to be sent to the specified email
    let lastEmail = await helper.getLastEmail();
    expect(lastEmail.type).toBe('confirm-match-query');
    expect(lastEmail.recipient).toBe('test@example.com');

    // When we then confirm the email
    const confirmResponse = await request(config.API_URL).get('/v1/matchquery/by-token').query({
      token: lastEmail.data,
      redirect_url: 'https://projecttogether.org',
    });
    expect(confirmResponse.statusCode).toBe(302);
    expect(confirmResponse.get('Location')).toContain('https://projecttogether.org');

    // Then we expect an email to be sent to the matched organization
    lastEmail = await helper.getLastEmail();
    expect(lastEmail.type).toBe('match-result');
    expect(lastEmail.recipient).toBe('test@example.com');
  });

});
