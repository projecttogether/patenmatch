const request = require('supertest');
const config = require('../config');
const helper = require('../helper');

describe('QA process use case', () => {
  let organization;
  let matchStat;

  beforeAll(async () => {
    // Given an organization database with the given set
    organization = await helper.createOrganization('Test Org', 'test-org@example.com', '23564', 100, 5, [0, 1]);
    expect(organization).toHaveProperty('id');

    // and a match stat that matched to this organization many months ago
    matchStat = await helper.createMatchStat('Max', 'Mustermann', 'max@mustermann.com', organization.id, new Date('2022-01-01'));
  });

  afterAll(async () => {
    await helper.deleteMatchStat(matchStat);
    await helper.deleteOrganization(organization);
  });

  it('should run the QA process workflow for "not contacted" successfully', async () => {
    // When the match process is triggered
    const response = await request(config.API_URL).post('/v1/qa/launch_process').set('API_KEY', config.API_KEY).send({});
    expect(response.statusCode).toBe(200);
    expect(response.body.num_emails_sent).toBe(1);
    expect(response.body.num_processed).toBe(response.body.num_emails_sent);

    // Then a QA request email is sent to the user
    let qaRequestEmail = await helper.getLastEmail();
    expect(qaRequestEmail.subject).toContain('Answer received');
    expect(qaRequestEmail.recipient).toBe('max@mustermann.com');

    // When we press "not contacted"
    const notContactedLink = qaRequestEmail.text.match(/(https?:\/\/.+\/v1\/qa\/store_result.*contacted=False)/)[1];
    const notContactedResponse = await request('').get(notContactedLink);
    expect(notContactedResponse.statusCode).toBe(200);
    expect(notContactedResponse.text).toContain('We are sorry'); // identify negative response

    // Then a reminder email is sent to the organization
    let reminderEmail = await helper.getLastEmail();
    expect(reminderEmail.subject).toContain('Reminder');
    expect(reminderEmail.recipient).toBe('test-org@example.com');

    // Then the match stat is added to the not-contacted list
    let notContactedListResponse = await request(config.API_URL).get(`/v1/qa/not_contacted/${organization.id}`).set('API_KEY', config.API_KEY);
    expect(notContactedListResponse.statusCode).toBe(200);
    expect(notContactedListResponse.body.length).toBe(1);
  });
});
