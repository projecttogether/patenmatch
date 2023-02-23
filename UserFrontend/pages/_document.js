import { Head, Html, Main, NextScript } from "next/document";

import i18nConfig from "@/next-i18next.config";

export default function Document() {
  return (
    <Html className="bg-slate-50 antialiased" lang="de">
      <Head>
        {i18nConfig.i18n.locales.map((lang, index) => {
          return (
            <link
              key={index}
              rel="alternate"
              hrefLang={lang}
              href={`https://patenmatch.de/${lang}/`}
            />
          );
        })}
      </Head>
      <body>
        <Main />
        <NextScript />
      </body>
    </Html>
  );
}
