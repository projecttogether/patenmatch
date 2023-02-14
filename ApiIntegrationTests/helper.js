const request = require('supertest');
const config = require('./config');

module.exports = {

  getLastEmail: async () => {
    const response = await request(config.API_URL).get(`/v1/testing/last-email`);
    return response.body;
  },

  getLastEmails: async () => {
    const response = await request(config.API_URL).get(`/v1/testing/last-emails`);
    return response.body;
  },

  clearLastEmails: () => module.exports.getLastEmails(),

  createOrganization: async (name, email, postalAddress, maxDistance, capacity, targetGroups) => {
    const response = await request(config.API_URL).post('/v1/organization').set('API_KEY', config.API_KEY).send({
      enabled_newcomer: true,
      enabled_locals: true,
      name,
      email,
      website_url: 'http://example.com',
      target_groups: targetGroups,
      address: postalAddress,
      max_distance: maxDistance,
      capacity,
      info_text: 'This is a test org',
    });
    expect(response.statusCode).toBe(200);
    return response.body;
  },

  deleteOrganization: async (organization) => {
    await request(config.API_URL).delete(`/v1/organization/${organization.id}`);
  },

  createMatchStat: async (firstName, lastName, email, matchedOrganizationId, createdAt) => {
    const response = await request(config.API_URL).post('/v1/match_stat').set('API_KEY', config.API_KEY).send({
      first_name: firstName,
      last_name: lastName,
      email,
      matched_organization_id: matchedOrganizationId,
      created_at: createdAt,
    });
    expect(response.statusCode).toBe(200);
    return response.body;
  },

  deleteMatchStat: async (matchStat) => {
    const response = await request(config.API_URL).delete(`/v1/match_stat/${matchStat.id}`).set('API_KEY', config.API_KEY);
  },

};
