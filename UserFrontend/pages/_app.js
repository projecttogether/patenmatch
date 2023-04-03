import "../styles/globals.css";

import Script from "next/script";
import { Inter } from "next/font/google";

import { appWithTranslation } from "next-i18next";

const inter = Inter({
  subsets: ["latin"],
  variable: "--font-inter",
});

const MyApp = ({ Component, pageProps }) => {
  return (
    <div className={`${inter.variable} font-sans`}>
      {process.env.NEXT_PUBLIC_ENABLE_TRACKING === "True" && (
        <Script strategy="afterInteractive" id="matomoAnalytics">
          {`
          var _paq = window._paq = window._paq || [];
          _paq.push(["disableCookies"]);
          _paq.push(['trackPageView']);
          _paq.push(['enableLinkTracking']);
          (function() {
            var u="https://projecttogether.matomo.cloud/";
            _paq.push(['setTrackerUrl', u+'matomo.php']);
            _paq.push(['setSiteId', '5']);
            var d=document, g=d.createElement('script'), s=d.getElementsByTagName('script')[0];
            g.async=true; g.src='//cdn.matomo.cloud/projecttogether.matomo.cloud/matomo.js'; s.parentNode.insertBefore(g,s);
          })();
        `}
        </Script>
      )}
      <Component {...pageProps} />
    </div>
  );
};
export default appWithTranslation(MyApp);
