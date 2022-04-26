module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {},
  },
  plugins: [
    require('daisyui'),
  ],
  daisyui: {
    themes: [
      {
        projecttogether: {
          ...require("daisyui/src/colors/themes")["[data-theme=light]"],
          primary: "#027cdb",
        }
      }
    ]
  }
}
