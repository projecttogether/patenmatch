#!/usr/bin/env node
'use strict';
const yargs = require('yargs');
const { generateI18Next } = require('./generate_i18next');
const { parseCsv } = require('./parse_csv');

// Parse command line
const argv = yargs
  .option('csv', { type: 'string', describe: 'Multilingual CSV file path', demandOption: true })
  .option('out-base-path', { type: 'string', describe: 'Base directory to create the translation files in', demandOption: true })
  .option('name', { type: 'string', describe: 'Name (namespace) of the translation file', demandOption: true })
  .option('string-id-column', { type: 'string', describe: 'Name of the column containing the string id', default: 'String ID' })
  .help()
  .argv;

// Parse and generate data in an async context
(async () => {
  const [translationData, languages] = await parseCsv(argv.csv, argv.stringIdColumn);
  generateI18Next(translationData, languages, argv.outBasePath, argv.name);
  console.log('Done!');
})();
