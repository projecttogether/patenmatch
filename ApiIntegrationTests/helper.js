const request = require('supertest');
const config = require('./config');

module.exports = {

  getLastEmail: async () => {
    const response = await request(config.API_URL).get(`/v1/testing/last-email`);
    return response.body;
  },

};
