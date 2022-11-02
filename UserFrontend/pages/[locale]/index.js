import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"
import { Disclosure, Transition } from "@headlessui/react"

import Container from "../../components/Container"
import Section from "../../components/Section"
import Modal from "../../components/Modal"

import ContactForm from "../../components/ContactForm"
import useSWR, { SWRConfig } from "swr"
import { useRouter } from "next/router"

const HeroImage = ({ children }) => {
  return (
    <div className=" h-80 overflow-hidden rounded-t-md bg-hero bg-cover ">
      <div className="flex h-full w-full items-center bg-gradient-to-b from-slate-500 align-middle">
        <p className="p-10 text-5xl text-white md:text-6xl ">{children}</p>
      </div>
    </div>
  )
}

const LogoGrid = ({ logoPaths }) => {
  return (
    <div className="grid grid-cols-12 items-center gap-8 py-3 sm:gap-10">
      {logoPaths.map((logoPath, index) => {
        return (
          <div key={index} className="col-span-12 sm:col-span-4">
            <div className="mx-auto w-1/2 sm:w-5/6">
              <img src={logoPath} alt="Patenmatch Logo" layout="responsive" />
            </div>
          </div>
        )
      })}
    </div>
  )
}

const Faq = () => {
  const faq_list = {
    "Do you help customers?": "No",
    "Do you offer technical support?": "No",
    "Can I be matched?": "No",
    "Why does this throw an error?": "No",
  }

  return Object.entries(faq_list).map(([question, answer], index) => {
    return (
      <Disclosure key={index} as="div" className="mt-2 first:mt-0">
        {({ open }) => (
          <>
            <Disclosure.Button className="flex w-full justify-between rounded-lg bg-slate-100 px-4 py-4 text-left text-sm font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring focus-visible:ring-slate-500 focus-visible:ring-opacity-75">
              <span>{question}</span>
              <svg
                xmlns="http://www.w3.org/2000/svg"
                fill="none"
                viewBox="0 0 24 24"
                strokeWidth="2.5"
                stroke="currentColor"
                className={`${
                  open ? "rotate-180 transform" : "rotate-0"
                } "h-4 text-slate-700"  w-4`}
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  d="M19.5 8.25l-7.5 7.5-7.5-7.5"
                />
              </svg>
            </Disclosure.Button>
            <Disclosure.Panel className="px-4 pt-4 pb-2 text-sm text-gray-500">
              {answer}
            </Disclosure.Panel>
          </>
        )}
      </Disclosure>
    )
  })
}

const Homepage = ({ targetGroupsFallback }) => {
  const { t, i18n } = useTranslation("common")
  const logoPaths = [
    "/orgs/1.png",
    "/orgs/2.jpg",
    "/orgs/3.jpg",
    "/orgs/4.jpg",
    "/orgs/5.png",
    "/orgs/6.png",
  ]

  const router = useRouter()
  const matchFound = router.query?.match_found

  // !-- TODO: Fix loading of the target groups --!
  // const fetcher = async (url) => await fetch(url).then((r) => r.json())
  // const { targetGroupsLanguage, error } = useSWR(
  //   `https://api.patenmatch.de/v1/target_group?language=${i18n.language}`,
  //   fetcher,
  //   { fallbackData: targetGroupsFallback },
  // )

  const fetcher = async (url) => {
    const res = await fetch(url)

    // If the status code is not in the range 200-299,
    // we still try to parse and throw it.
    if (!res.ok) {
      const error = new Error("An error occurred while fetching the data.")
      // Attach extra info to the error object.
      error.info = await res.json()
      error.status = res.status
      throw error
    }

    return res.json()
  }

  const { targetGroupsLanguage, error } = useSWR(
    `https://api.patenmatch.de/v1/target_group?language=${i18n.language}`,
    fetcher,
    { fallbackData: targetGroupsFallback },
  )

  return (
    <SWRConfig value={{ targetGroupsFallback }}>
      <main dir={i18n.dir(i18n.language)}>
        {matchFound !== undefined && <Modal matchFound={matchFound}></Modal>}
        <Container>
          <div className="mx-auto flex max-w-4xl flex-col items-start justify-center border-gray-200  dark:border-gray-700">
            <div className="h-4" />
            <Section padding={false}>
              <HeroImage>{t("hero")}</HeroImage>
              <div className="px-4 py-4">
                <h4 className="text-lg font-medium">
                  Patenschaftsprogramme verbinden ankommende Geflüchtete mit
                  Personen in Deutschland, die helfen und neue Freundschaften
                  knüpfen wollen.
                </h4>
                <p className="text-sm">
                  Paten und Patinnen unterstützen Dich, damit Du einen guten
                  Start in Deutschland hast (z.B. Sport, Kultur, Uni, Kochen,
                  Freundschaften…). Es gibt viele verschiedene
                  Patenschaftsprogramme in ganz Deutschland. Wir finden für Dich
                  und Deinen Bedarf ein passendes Patenschaftsprogramm in Deiner
                  Stadt.
                </p>
                <div className="h-4" />
                <h4 className="text-lg font-medium ">
                  Wie funktioniert&apos;s?
                </h4>
                <ol className="list-inside list-decimal text-sm">
                  <li>Fülle das Formular aus und klicke auf Absenden.</li>
                  <li>
                    Wir leiten Deine Anfrage an ein passendes
                    Patenschaftsprogramm weiter.
                  </li>
                  <li>
                    Das Patenschaftsprogramm meldet dir zurück, ob sie Dich mit
                    einem passenden Paten oder Patin in Deiner Stadt verbinden
                    können.
                  </li>
                </ol>
              </div>
            </Section>
            <div className="h-4" />
            <Section>
              <h4 className="text-lg font-medium">Los geht&apos;s</h4>
              <ContactForm
                targetGroups={targetGroupsFallback}
                language={i18n.language}
              ></ContactForm>
            </Section>
            <div className="h-4" />
            <Section>
              <h4 className="text-lg font-medium">Mehr über patenmatch</h4>
              <Faq></Faq>
            </Section>
            <div className="h-4" />
            <Section>
              <h4 className="text-lg font-medium">
                Patenschaftsorganisationen
              </h4>
              <LogoGrid logoPaths={logoPaths}></LogoGrid>
              <p>... und viele mehr!</p>
            </Section>
          </div>
        </Container>
      </main>
    </SWRConfig>
  )
}

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
})

export async function getStaticProps(context) {
  const API_URL = "https://api.patenmatch.de"
  const res = await fetch(`${API_URL}/v1/target_group`)
  const targetGroupsFallback = await res.json()

  return {
    props: {
      ...(await serverSideTranslations(
        context?.params?.locale,
        ["common", "footer"],
        i18nextConfig,
      )),
      targetGroupsFallback,
    },
  }
}

export default Homepage
