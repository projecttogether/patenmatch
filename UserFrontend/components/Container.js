import Head from "next/head"

import Navbar from "./Navbar"
import Footer from "./Footer"

import styles from "../styles/Container.module.css"

export default function Container({
  children,
  markdown = false,
  ...customMeta
}) {
  const meta = {
    title: "Support for refugees in Germany",
    ...customMeta,
  }

  return (
    <>
      <Navbar />
      <div className="flex flex-col items-center bg-sky-50 px-2 font-sans md:px-8">
        <Head>
          <title>{meta.title}</title>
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
  )
}
