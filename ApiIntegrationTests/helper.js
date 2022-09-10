const request = require('supertest');
const config = require('./config');

module.exports = {

  getLastEmail: async () => {
    const response = await request(config.API_URL).get(`/v1/testing/last-email`);
    return response.body;
  },

  createOrganization: async (name, email, postalAddress, maxDistance, capacity, targetGroups) => {
    const response = await request(config.API_URL).post('/v1/organization').set('API_KEY', config.API_KEY).send({
      enabled: true,
      name,
      email,
      target_groups: targetGroups,
      address: postalAddress,
      max_distance: maxDistance,
      capacity,
    });
    expect(response.statusCode).toBe(200);
    return response.body;
  },

  deleteOrganization: async (organization) => {
    await request(config.API_URL).delete(`/v1/organization/${organization.id}`);
  },

};
