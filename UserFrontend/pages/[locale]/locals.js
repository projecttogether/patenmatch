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
    postal_adress: 10179,
    target_groups: ["Kinder", "Jugendliche", "Senioren"],
  },
  {
    id: 1,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Erwachsene"],
  },
  {
    id: 2,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Jugendliche", "Erwachsene", "Kinder"],
  },
  {
    id: 3,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://www.balu-und-du.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Jugendliche"],
  },
  {
    id: 4,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Kinder", "Erwachsene"],
  },
  {
    id: 5,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    postal_adress: 10179,
    target_groups: ["Erwachsene", "Jugendliche"],
  },
]

const LinkIcon = ({ className }) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    fill="none"
    viewBox="0 0 24 24"
    strokeWidth={1.5}
    stroke="currentColor"
    className={className}
  >
    <path
      strokeLinecap="round"
      strokeLinejoin="round"
      d="M13.19 8.688a4.5 4.5 0 011.242 7.244l-4.5 4.5a4.5 4.5 0 01-6.364-6.364l1.757-1.757m13.35-.622l1.757-1.757a4.5 4.5 0 00-6.364-6.364l-4.5 4.5a4.5 4.5 0 001.242 7.244"
    />
  </svg>
)

const MapPinIcon = ({ className }) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    fill="none"
    viewBox="0 0 24 24"
    strokeWidth={1.5}
    stroke="currentColor"
    className={className}
  >
    <path
      strokeLinecap="round"
      strokeLinejoin="round"
      d="M15 10.5a3 3 0 11-6 0 3 3 0 016 0z"
    />
    <path
      strokeLinecap="round"
      strokeLinejoin="round"
      d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1115 0z"
    />
  </svg>
)

const TargetGroupIcon = ({ className }) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    fill="none"
    viewBox="0 0 24 24"
    strokeWidth={1.5}
    stroke="currentColor"
    className={className}
  >
    <path
      strokeLinecap="round"
      strokeLinejoin="round"
      d="M18 18.72a9.094 9.094 0 003.741-.479 3 3 0 00-4.682-2.72m.94 3.198l.001.031c0 .225-.012.447-.037.666A11.944 11.944 0 0112 21c-2.17 0-4.207-.576-5.963-1.584A6.062 6.062 0 016 18.719m12 0a5.971 5.971 0 00-.941-3.197m0 0A5.995 5.995 0 0012 12.75a5.995 5.995 0 00-5.058 2.772m0 0a3 3 0 00-4.681 2.72 8.986 8.986 0 003.74.477m.94-3.197a5.971 5.971 0 00-.94 3.197M15 6.75a3 3 0 11-6 0 3 3 0 016 0zm6 3a2.25 2.25 0 11-4.5 0 2.25 2.25 0 014.5 0zm-13.5 0a2.25 2.25 0 11-4.5 0 2.25 2.25 0 014.5 0z"
    />
  </svg>
)

const AboutSection = ({ local, onClick }) => {
  const [isExpanded, setIsExpanded] = useState(false)

  return (
    <div key={local.id} className="w-full text-left focus-visible:outline-none">
      <Section className="cursor-pointer lg:duration-75 lg:ease-linear lg:hover:-translate-x-0.5 lg:hover:-translate-y-0.5 lg:hover:shadow-md lg:hover:shadow-slate-200">
        <div className="grid grid-cols-8 gap-1 lg:gap-8" onClick={onClick}>
          <div className="col-span-8 h-20 w-20 bg-white p-1 lg:col-span-1">
            <img
              src={local.logo}
              alt="Logo"
              layout="responsive"
              className="h-full w-full object-contain object-left"
            />
          </div>
          <div className="col-span-7">
            <h1 className="break-words text-2xl font-bold">{local.name}</h1>
            <div className="h-2" />
            <div className="flex flex-col space-y-2 text-sm text-slate-500 md:flex-row md:space-y-0 md:space-x-6">
              <div className="flex cursor-pointer flex-row items-center space-x-2 hover:text-slate-700">
                <LinkIcon className="h-4 w-4" />
                <a href={local.link}>Webseite</a>
              </div>
              <div className="flex flex-row items-center space-x-2">
                <MapPinIcon className="h-4 w-4" />
                <p>{local.postal_adress}</p>
              </div>
              <div className="flex flex-row items-center space-x-2">
                <TargetGroupIcon className="h-4 w-4" />
                <p>{local.target_groups.join(", ")}</p>
              </div>
            </div>
            <div className="h-2" />
            <p className={`w-full ${!isExpanded ? "line-clamp-2" : ""}`}>
              {local.description}
            </p>
            {!isExpanded && (
              <button
                type="button"
                className="mt-2 inline-block text-sm font-semibold leading-6 text-slate-500 hover:text-slate-700 active:text-slate-900"
                onClick={() => setIsExpanded(true)}
              >
                Mehr anzeigen
              </button>
            )}
          </div>
        </div>
      </Section>
    </div>
  )
}

const About = () => {
  const { t, i18n } = useTranslation("common")

  const [selected, setSelected] = useState(undefined)
  // const [showModal, setShowModal] = useState(false)

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6 lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-lg font-bold sm:text-xl">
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
            <div className="mt-1 flex flex-col space-y-2 sm:flex-row sm:space-x-2 ">
              <input
                type="text"
                minLength={5}
                maxLength={5}
                name="zipcode"
                id="zipcode"
                className="grow rounded-md border-gray-300 text-sm shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
                placeholder="10567"
                aria-describedby="zipcode"
              />
              <button
                type="submit"
                className="rounded-md bg-slate-200 py-2 px-4 text-sm font-medium text-slate-900"
              >
                Search
              </button>
            </div>
          </Section>
        </div>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
          <main className="col-span-12 space-y-2">
            {localsData.map((local) => {
              return (
                <AboutSection
                  key={local.id}
                  local={local}
                  onClick={() => setSelected(local)}
                />
              )
            })}
          </main>
          {selected && (
            <ContactModal
              title={`Jetzt anmelden bei ${selected?.name}`}
              text="Das ist ein Text. Hier könnten wir zum Beispiel beschreiben, wie eine Anmeldung bei der Organisation funktioniert. Darüberhinaus können wir auch noch den Prozess beschreiben."
              callback={setSelected(undefined)}
            />
          )}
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
