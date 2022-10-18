module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        error: 'red',
      }
    },
  },
  plugins: [
    require('daisyui'),
  ],
  daisyui: {
    themes: [
      {
        projecttogether: {
          ...require("daisyui/src/colors/themes")["[data-theme=light]"],
          primary: "#3a768b",
        }
      }
    ]
  }
}
