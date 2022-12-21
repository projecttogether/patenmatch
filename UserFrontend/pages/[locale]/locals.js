import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"

import Container from "../../components/Container"
import Section from "../../components/Section"
import { ContactModal } from "../../components/Modal"
import { useState } from "react"

const localsData = [
  {
    id: 0,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://www.balu-und-du.de/",
    target_groups: ["Kinder", "Jugendliche", "Senioren"],
  },
  {
    id: 1,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    target_groups: ["Senioren", "Erwachsene"],
  },
  {
    id: 2,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    target_groups: ["Senioren", "Jugendliche", "Erwachsene", "Kinder"],
  },
  {
    id: 3,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://www.balu-und-du.de/",
    target_groups: ["Senioren", "Jugendliche"],
  },
  {
    id: 4,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    target_groups: ["Senioren", "Kinder", "Erwachsene"],
  },
  {
    id: 5,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    target_groups: ["Erwachsene", "Jugendliche"],
  },
]

const About = () => {
  const { t, i18n } = useTranslation("common")

  const [selected, setSelected] = useState(undefined)
  const [showModal, setShowModal] = useState(false)

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6  lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-lg font-bold  sm:text-xl">
              Finde jetzt die passende Organisation für dich!
            </h2>
            <div className="h-4" />
            <div className="flex justify-between">
              <label
                htmlFor="zipcode"
                className="block text-sm font-medium text-gray-700"
              >
                Zipcode
              </label>
            </div>
            <div className="mt-1 flex space-x-2">
              <input
                type="text"
                minLength={5}
                maxLength={5}
                name="zipcode"
                id="zipcode"
                className="grow rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
                placeholder="10567"
                aria-describedby="zipcode"
              />
              <button
                type="submit"
                className="inline-flex justify-center rounded-md border border-transparent bg-slate-200 px-4 py-2 text-sm font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-slate-500 focus-visible:ring-offset-2"
              >
                Search
              </button>
            </div>
          </Section>
        </div>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
          <main className="col-span-12 space-y-2 md:col-span-6">
            {localsData.map((local) => {
              return (
                <button
                  key={local.id}
                  className="text-left  focus-visible:outline-none"
                  onClick={() => setSelected(local)}
                >
                  <Section
                    className="duration-75 ease-linear hover:-translate-x-0.5 hover:-translate-y-0.5 hover:shadow-md hover:shadow-slate-200"
                    border={selected?.id === local.id}
                  >
                    <h1 className="text-lg font-medium">{local.name}</h1>
                    <p className="w-full">
                      {local.description.length >= 60
                        ? `${local.description.substring(0, 60)}...`
                        : local.description}
                    </p>
                  </Section>
                </button>
              )
            })}
          </main>
          <aside className="hidden md:col-span-6 md:block">
            {selected ? (
              <div className="sticky top-6 space-y-4">
                <Section>
                  <div className="divide-y">
                    <div className="pb-4">
                      <div className="flex gap-2">
                        <div className="h-28 w-28 border border-slate-600 bg-white p-1">
                          <img
                            src={selected?.logo}
                            alt="Logo"
                            layout="responsive"
                            className="h-full w-full object-contain object-left"
                          />
                        </div>
                        <h1 className="inline text-lg font-medium">
                          {selected?.name}
                        </h1>
                      </div>

                      <p className="pt-2">{selected?.description}</p>
                      <p className="inline">Webseite: </p>
                      <a
                        href={selected?.link}
                        className="inline-block cursor-pointer pt-2 font-medium text-gray-700 underline decoration-dotted decoration-1 underline-offset-4"
                      >
                        {selected?.link}
                      </a>
                    </div>
                    <div className="pt-4">
                      <button
                        type="button"
                        className="inline-flex justify-center rounded-md border border-transparent bg-slate-600 py-2 px-4 text-base font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 sm:w-auto"
                        onClick={() => setShowModal(!showModal)}
                      >
                        Anmelden
                      </button>
                    </div>
                  </div>

                  {showModal && (
                    <ContactModal
                      title={`Jetzt anmelden bei ${selected?.name}`}
                      text="Das ist ein Text. Hier könnten wir zum Beispiel beschreiben, wie eine Anmeldung bei der Organisation funktioniert. Darüberhinaus können wir auch noch den Prozess beschreiben."
                    />
                  )}
                </Section>
              </div>
            ) : (
              <></>
            )}
          </aside>
        </div>
      </Container>
    </main>
  )
}

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
})

export const getStaticProps = async (ctx) => ({
  props: {
    ...(await serverSideTranslations(
      ctx?.params?.locale,
      ["common"],
      i18nextConfig,
    )),
  },
})

export default About
