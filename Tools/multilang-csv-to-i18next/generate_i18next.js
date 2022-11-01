'use strict';
const { putDotKeyIntoNestedObject } = require('./object_utils');
const fs = require('fs');
const { join } = require('path');

/**
 * Generates i18next files from a translation object
 * that was previously parsed from a multilingual CSV file
 * @param {object} translationData String-id indexed translations object
 */
function generateI18Next(translationData, languages, outBasePath, name) {
  if (!fs.existsSync(outBasePath)) {
    fs.mkdirSync(outBasePath);
  }

  for (const language of languages) {
    console.log(`Processing language: ${language}`);

    const languageDirPath = join(outBasePath, language);
    if (!fs.existsSync(languageDirPath)) {
      fs.mkdirSync(languageDirPath);
    }

    const i18nextData = buildI18NextForLanguage(translationData, language);
    writeJsonObjectToFile(join(languageDirPath, `${name}.json`), i18nextData);
  }
}

/**
 * Builds a i18next JSON object for a given language
 * @param {object} translationData String-id indexed translation data parsed from CSV
 * @param {string} language Language to generate for
 * @returns Returns a JSON object in i18next format
 */
function buildI18NextForLanguage(translationData, language) {
  const translationsInLanguage = Object.entries(translationData)
    .map(([stringId, translations]) => [stringId, translations[language]]);

  const obj = {};
  for (const [stringId, translation] of translationsInLanguage) {
    if (translation.length > 0) { // only use non-empty fields
      putDotKeyIntoNestedObject(obj, stringId, translation);
    }
  }

  return obj;
}

/**
 * Writes a pretty-formatted JSON object to a file
 * @param {string} path Path to json file
 * @param {object} obj JSON object
 */
function writeJsonObjectToFile(path, obj) {
  fs.writeFileSync(path, JSON.stringify(obj, null, 2));
}

module.exports = {
  generateI18Next,
  buildI18NextForLanguage,
};
