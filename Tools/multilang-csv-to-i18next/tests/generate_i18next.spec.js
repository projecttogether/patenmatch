'use strict';
const { buildI18NextForLanguage } = require('../generate_i18next');

describe('I18next generator', () => {
  const TRANSLATION_DATA = {
    'target_group.family.name': { en: 'Family', de: 'Familie', uk: 'Родина' },
    'target_group.family.desc': {
      en: 'You are looking for companionship and support in various matters for your, or a, family.',
      de: 'Du suchst Begleitung und Unterstützung in verschiedenen Belangen für deine, bzw. eine Familie.',
    }
  };

  it('should generate i18next json data', () => {
    const i18nextDataEn = buildI18NextForLanguage(TRANSLATION_DATA, 'en');
    expect(i18nextDataEn.target_group.family.name).toBe('Family');

    const i18nextDataDe = buildI18NextForLanguage(TRANSLATION_DATA, 'de');
    expect(i18nextDataDe.target_group.family.name).toBe('Familie');
  });
});
