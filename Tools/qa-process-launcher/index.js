'use strict';

const process = require('process');
const axios = require('axios');

const config = {
  headers: {
    'API_KEY': process.env.API_KEY,
  }
};

exports.handler = () => {
  axios.post('https://api.patenmatch.de/v1/qa/launch_process', null, config).then(response => {
    console.log(response.data);
  })
};
