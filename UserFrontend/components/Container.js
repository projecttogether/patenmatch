import Head from "next/head";
import { clsx } from "clsx";

import { Footer } from "@/components/Footer";
import { Navbar } from "@/components/Navbar";
import styles from "@/styles/Container.module.css";

export const Container = ({ children, markdown = false, ...customMeta }) => {
  const meta = {
    title: "Support for refugees in Germany",
    ...customMeta,
  };

  return (
    <>
      <Navbar />
      <div className="flex flex-col items-center bg-slate-50 px-2 font-sans md:px-8">
        <Head>
          <title>{meta.title}</title>
          <meta
            name="description"
            content="Patenmatch matches refugees to tandem organizations."
          />
          <meta
            property="og:title"
            content="Patenmatch - Support for refugees in Germany."
          />
          <meta
            property="og:description"
            content="Patenmatch matches refugees to tandem organizations."
          />
          <meta
            property="og:image"
            content="https://patenmatch.de/header.webp"
          />
          <meta property="author" content="Raphael Reimann" />
          <meta property="copyright" content="ProjectTogether gGmbH" />
          <meta
            name="viewport"
            content="initial-scale=1.0, width=device-width"
          />
        </Head>

        <main id="skip" className="flex w-full max-w-4xl flex-col">
          <div className={markdown ? styles.post : ""}>{children}</div>
        </main>
        <div className="h-8" />
        <Footer />
      </div>
    </>
  );
};

export const ContainerTest = ({
  children,
  markdown = false,
  ...customMeta
}) => {
  const meta = {
    title: "Support for refugees in Germany",
    ...customMeta,
  };

  return (
    <>
      <Navbar />
      <div className="flex flex-col items-center bg-white px-2 font-sans md:px-8">
        <Head>
          <title>{meta.title}</title>
          <meta
            name="description"
            content="Patenmatch matches refugees to tandem organizations."
          />
          <meta
            property="og:title"
            content="Patenmatch - Support for refugees in Germany."
          />
          <meta
            property="og:description"
            content="Patenmatch matches refugees to tandem organizations."
          />
          <meta
            property="og:image"
            content="https://patenmatch.de/header.webp"
          />
          <meta property="author" content="Raphael Reimann" />
          <meta property="copyright" content="ProjectTogether gGmbH" />
          <meta
            name="viewport"
            content="initial-scale=1.0, width=device-width"
          />
        </Head>

        <main id="skip" className="flex w-full flex-col">
          <div className={markdown ? styles.post : ""}>{children}</div>
        </main>
        <Footer />
      </div>
    </>
  );
};

export const SmallContainer = ({ className, markdown, ...props }) => {
  return (
    <div
      className={clsx(
        "mx-auto max-w-7xl px-4 sm:px-6 lg:px-8",
        markdown && styles.post,
        className,
      )}
      {...props}
    />
  );
};
