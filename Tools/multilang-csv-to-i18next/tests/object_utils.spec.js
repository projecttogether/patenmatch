'use strict';
const { putDotKeyIntoNestedObject } = require('../object_utils');

describe('putDotKeyIntoNestedObject', () => {

  it('should put the right keys into it', () => {
    const obj = {};
    putDotKeyIntoNestedObject(obj, 'one.two.three', 42);

    expect(obj.one.two.three).toBe(42);
  });

});
