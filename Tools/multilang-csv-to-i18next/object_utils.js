'use strict';

/**
 * Puts a value by a dotted key path into a nested object.
 * See tests for a usage example.
 * @param {object} obj Object you want to add the property to
 * @param {string} key Dotted path to the object entry
 * @param {any} value Value to add
 */
function putDotKeyIntoNestedObject(obj, key, value) {
  const parts = key.split('.');

  while (parts.length > 1) {
    const part = parts.shift();
    if (typeof obj[part] === 'undefined') {
      obj[part] = {};
    }

    obj = obj[part];
  }

  obj[parts[parts.length - 1]] = value;
}

module.exports = {
  putDotKeyIntoNestedObject,
}
