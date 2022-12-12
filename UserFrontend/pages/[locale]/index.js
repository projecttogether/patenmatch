import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"

import Container from "../../components/Container"
import Section from "../../components/Section"
import Modal from "../../components/Modal"
import { Disclosure, Transition } from "@headlessui/react"
import ContactForm from "../../components/ContactForm"

import useSWR, { SWRConfig, unstable_serialize } from "swr"
import { useRouter } from "next/router"
import { useState, useEffect } from "react"

const HeroImage = ({ children }) => {
  return (
    <div className=" h-80 overflow-hidden rounded-t-md bg-hero bg-cover ">
      <div className="flex h-full w-full items-center bg-gradient-to-b from-slate-500 align-middle">
        <p className="p-10 text-5xl text-white md:text-6xl ">{children}</p>
      </div>
    </div>
  )
}

const LanguageNotice = ({ t }) => {
  return (
    <div className="rounded-md bg-slate-100 p-4">
      <div className="flex">
        <div className="flex-shrink-0">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            fill="none"
            viewBox="0 0 24 24"
            strokeWidth="1.5"
            stroke="currentColor"
            className="h-6 w-6"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M11.25 11.25l.041-.02a.75.75 0 011.063.852l-.708 2.836a.75.75 0 001.063.853l.041-.021M21 12a9 9 0 11-18 0 9 9 0 0118 0zm-9-3.75h.008v.008H12V8.25z"
            />
          </svg>
        </div>
        <div className="flex-1 ltr:ml-3 rtl:mr-3 md:flex md:justify-between">
          <p className="text-sm text-slate-700">{t("language_notice")}</p>
        </div>
      </div>
    </div>
  )
}

const LogoGrid = ({ logoPaths }) => {
  return (
    <div className="grid grid-cols-12 items-center gap-8 py-3 sm:gap-10">
      {logoPaths.map((logoPath, index) => {
        return (
          <div key={index} className="col-span-10 sm:col-span-6 md:col-span-4">
            <div className="mx-auto w-1/2 sm:w-5/6">
              <img src={logoPath} alt="Patenmatch Logo" layout="responsive" />
            </div>
          </div>
        )
      })}
    </div>
  )
}

const Faq = ({ t }) => {
  let faq_list = {
    [t("faq_1.question")]: [
      t("faq_1.answer_1"),
      t("faq_1.answer_2"),
      t("faq_1.answer_3"),
      t("faq_1.answer_4"),
    ],
    [t("faq_2.question")]: [
      t("faq_2.answer_1"),
      t("faq_2.answer_2"),
      t("faq_2.answer_3"),
    ],
    [t("faq_3.question")]: [t("faq_3.answer_1"), t("faq_3.answer_2")],
    [t("faq_4.question")]: [t("faq_4.answer_1"), t("faq_4.answer_2")],
  }

  return (
    <div>
      {Object.entries(faq_list).map(([question, answer_parts], index) => {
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
                <Transition
                  show={open}
                  enter="transition duration-30 ease-out"
                  enterFrom="transform scale-100 opacity-0"
                  enterTo="transform scale-100 opacity-100"
                  leave="transition duration-30 ease-out"
                  leaveFrom="transform scale-100 opacity-100"
                  leaveTo="transform scale-100 opacity-0"
                >
                  <Disclosure.Panel
                    className="px-4 pt-4 pb-2 text-sm text-gray-500"
                    static
                  >
                    {answer_parts.map((answer_part, j) => (
                      <p className="mb-2" key={j}>
                        {answer_part}
                      </p>
                    ))}
                  </Disclosure.Panel>
                </Transition>
              </>
            )}
          </Disclosure>
        )
      })}
    </div>
  )
}

const Homepage = ({ targetGroupsFallback, API_URL }) => {
  const { t, i18n } = useTranslation("common")

  const router = useRouter()
  const matchFound = router.query?.match_found

  const [data, setData] = useState(null)
  const [isLoading, setLoading] = useState(false)

  useEffect(() => {
    setLoading(true)
    fetch(`${API_URL}/v1/target_group?language=${i18n.language}`)
      .then((res) => res.json())
      .then((data) => {
        setData(data)
        setLoading(false)
      })
  }, [i18n.language])

  const logoPaths = [
    "/orgs/1.webp",
    "/orgs/2.webp",
    "/orgs/3.webp",
    "/orgs/4.jpg",
    "/orgs/5.webp",
    "/orgs/6.webp",
  ]

  return (
    <main dir={i18n.dir(i18n.language)}>
      {matchFound !== undefined && (
        <Modal
          title={
            matchFound == "true" ? t("positive.alert") : t("negative.title")
          }
          text={
            matchFound == "true"
              ? `${t("positive.time")} ${t("positive.process")}`
              : `${t("negative.description")}`
          }
          callback={() => null}
          t={t}
        ></Modal>
      )}
      <Container>
        <div className="mx-auto flex max-w-full flex-col items-start justify-center border-gray-200  dark:border-gray-700">
          <div className="h-4" />
          <Section padding={false}>
            <HeroImage>{t("headline")}</HeroImage>
            <div className="px-8 py-8">
              <h4 className="text-xl font-medium">{t("subtitle")}</h4>
              <div className="h-2" />
              <p className="text-sm">{t("tandem_description")}</p>
              <div className="h-8" />
              <h4 className="text-xl font-medium ">{t("how_works.heading")}</h4>
              <div className="h-2" />
              <ol className="list-outside list-decimal text-sm ltr:ml-4 rtl:mr-4">
                <li>{t("how_works.one")}</li>
                <li>{t("how_works.two")}</li>
                <li>{t("how_works.three")}</li>
              </ol>

              {i18n.language !== "de" ? (
                <>
                  <div className="h-8" /> <LanguageNotice t={t} />
                </>
              ) : null}
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="text-xl font-medium">{t("match_query.heading")}</h4>
            <div className="h-4" />
            <ContactForm
              targetGroups={data || targetGroupsFallback}
              language={i18n.language}
              API_URL={API_URL}
              t={t}
            ></ContactForm>
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="text-xl font-medium">{t("about_section.header")}</h4>
            <div className="h-4" />
            <Faq t={t}></Faq>
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="text-xl font-medium">
              {t("tandem_organizations_section.header")}
            </h4>
            <div className="h-4" />
            <LogoGrid logoPaths={logoPaths}></LogoGrid>
            <p>{t("tandem_organizations_section.more")}</p>
          </Section>
        </div>
      </Container>
    </main>
  )
}

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
})

export async function getStaticProps(context) {
  const API_URL = process.env.NEXT_PUBLIC_API_URL
  const res = await fetch(`${API_URL}/v1/target_group`)
  const targetGroupsFallback = await res.json()

  return {
    props: {
      ...(await serverSideTranslations(
        context?.params?.locale,
        ["common"],
        i18nextConfig,
      )),
      targetGroupsFallback,
      API_URL,
    },
  }
}

export default Homepage
