'use strict';
const { parseCsv } = require('../parse_csv');

describe('Parses a CSV file', () => {

  it('should parse a CSV file into a string-id indexed object', async () => {
    const [data, languages] = await parseCsv('tests/test_data/simple.csv');

    expect(typeof data).toBe('object');
    expect(data['target_group.family.name'].en).toBe('Family');
    expect(data['target_group.family.name'].de).toBe('Familie');

    expect(languages).toEqual(['en', 'de', 'uk']);
  });

});
