import Head from "next/head"

import Navbar from "./Navbar"
import Footer from "./Footer"

import styles from "../styles/Container.module.css"

export default function Container(props) {
  const { children, ...customMeta } = props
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

        <main id="skip" className="flex w-full flex-col pb-16 ">
          {children}
        </main>
        <Footer />
      </div>
    </>
  )
}

export function PrivacyContainer(props) {
  const { children, ...customMeta } = props
  const meta = {
    title: "DEVELOP",
    ...customMeta,
  }

  return (
    <>
      <Navbar />
      <div className="flex flex-col items-center bg-sky-50 font-sans">
        <Head>
          <title>{meta.title}</title>
          <meta
            name="viewport"
            content="initial-scale=1.0, width=device-width"
          />
        </Head>
        <div className="h-4" />
        <main id="skip" className="flex w-full flex-col px-2  md:px-8">
          <div className={styles.post}>{children}</div>
          <div className="h-8" />
          <Footer />
        </main>
      </div>
    </>
  )
}
