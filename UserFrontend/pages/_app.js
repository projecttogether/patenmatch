import "../styles/globals.css";

import { createInstance, MatomoProvider } from "@datapunt/matomo-tracker-react";
import { appWithTranslation } from "next-i18next";

const MyApp = ({ Component, pageProps }) => {
  const matomoInstance = createInstance({
    urlBase: "https://projecttogether.matomo.cloud",
    siteId: 5,
    disabled: !process.env.NEXT_PUBLIC_ENABLE_TRACKING, // optional, false by default. Makes all tracking calls no-ops if set to true.
    configurations: {
      disableCookies: true,
    },
  });

  return (
    <MatomoProvider value={matomoInstance}>
      <Component {...pageProps} />
    </MatomoProvider>
  );
};
export default appWithTranslation(MyApp);
