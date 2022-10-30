'use strict';
const csv = require('csv-parser');
const fs = require('fs');

/**
 * Parses a csv file into rows
 * @param {string} path Path to the csv file
 * @returns {array} An array of the csv rows without the headline
 */
function parseCsvRows(path) {
  return new Promise((resolve, reject) => {
    const rows = [];

    fs.createReadStream(path)
      .pipe(csv())
      .on('data', row => rows.push(row))
      .on('end', () => resolve(rows))
      .on('error', err => reject(err));
  });
}

/**
 * Parses a csv file into a string-id indexed object
 * @param {string} path Path to the csv file
 * @param {string} stringIdColumn Name of the string id column
 * @returns {[object, array]} a string-id indexed object containing the translations, e.g.
 *  {
 *    'my.string.id': {
 *      en: 'Hello',
 *      de: 'Hallo'
 *     }
 *   }
 */
async function parseCsv(path, stringIdColumn = 'String ID') {
  const rows = await parseCsvRows(path);

  const rowsWithoutStringId = rows.map(row => {
    const stringId = row[stringIdColumn];
    if (!stringId) {
      throw new Error('invalid string id in input file');
    }
    delete row[stringIdColumn];

    return [stringId, row];
  });

  const languages = Object.keys(rowsWithoutStringId[0][1]);

  return [Object.fromEntries(rowsWithoutStringId), languages];
}

module.exports = {
  parseCsv,
};
