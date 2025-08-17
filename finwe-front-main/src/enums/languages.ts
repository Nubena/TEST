export const languages = [
  { code: 'fr', designation: 'Français' },
  { code: 'en', designation: 'English' }
]

export type Language = typeof languages[number]
export const defaultLanguage: Language = languages[0]
