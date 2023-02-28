import "../styles/globals.css";

import Script from "next/script";

import { appWithTranslation } from "next-i18next";

const MyApp = ({ Component, pageProps }) => {
  return (
    <>
      {process.env.NEXT_PUBLIC_ENABLE_TRACKING === "True" && (
        <Script strategy="afterInteractive" id="matomoAnalytics">
          {`
          var _mtm = window._mtm = window._mtm || [];
          _mtm.push({'mtm.startTime': (new Date().getTime()), 'event': 'mtm.Start'});
          var d=document, g=d.createElement('script'), s=d.getElementsByTagName('script')[0];
          g.async=true; g.src='https://cdn.matomo.cloud/projecttogether.matomo.cloud/container_2zuiBGw5.js'; s.parentNode.insertBefore(g,s);
        `}
        </Script>
      )}
      <Component {...pageProps} />
    </>
  );
};
export default appWithTranslation(MyApp);
