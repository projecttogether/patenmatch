import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"

import Container from "../../components/Container"
import Section from "../../components/Section"
import { Faq } from "../../components/FAQ"
import { useState } from "react"

const LocalsInfo = () => {
  const { t, i18n } = useTranslation("common")

  const faq_list = {
    ["Wer betreibt patenmatch.de?"]: [
      "Betreibt wird Patenmatch von der gemeinnützigen Organisation ProjectTogether. Sie hat die Alliance4Ukraine initiiert: einen Zusammenschluss von über 500 zivilgesellschaftlichen Organisationen, Stiftungen, staatlichen Institutionen und Unternehmen. Die Alliance4Ukraine steht unter der Schirmherrschaft der Bundesministerin des Innern und für Heimat, Nancy Faeser, und der Beauftragten der Bundesregierung für Migration, Integration und Flüchtlinge, Reem Alabali Radovan. Patenmatch richtet sich ausdrücklich nicht nur an Menschen aus der Ukraine sondern an Menschen aus allen Herkunftsländern.",
    ],
    ["Wie viel Aufwand bedeutet patenmatch.de für meine Patenschaftsorganisation?"]:
      [
        "Die Registrierung dauert nur wenige Minuten. Danach beschränkt sich der Aufwand auf die Verarbeitung von Anfragen per E-Mail.",
        "So können sich die Organisationen auf ihre Kernkompetenz konzentrieren: Die Vermittlung von Patenschaften zwischen Menschen aus einer Region.",
      ],
    ["Ersetzt patenmatch.de die bestehenden Kanäle zur Vermittlung von Geflüchteten?"]:
      [
        "Nein. patenmatch.de ist ein zusätzlicher und unkomplizierter Kanal, über den Patenschaftsorganisationen mit interessierten Geflüchteten digital in Kontakt kommen können.",
      ],
    ["Entstehen durch die Teilnahme Verpflichtungen oder Kosten?"]: [
      "Nein. patenmatch.de ist und bleibt kostenlos und gemeinnützig. Die Teilnahme kann jederzeit unmittelbar widerrufen werden. Patenschaftsorganisationen sind auch nicht verpflichtet, ein Gesuch in eine Patenschaft zu vermitteln. Organisationen sollen lediglich auf ein Gesuch antworten – falls keine Kapazität besteht mit einer Absage.",
    ],
    ["Ist patenmatch.de datenschutzkonform?"]: [
      "Ja. Die Sammlung, Speicherung und Weiterleitung personenbezogener Daten ist datenschutzkonform. Kontaktdaten von Geflüchteten werden lediglich temporär gespeichert und nach vier Wochen automatisch gelöscht.",
    ],
  }

  const features = [
    {
      name: "Angebotsvermittlung",
      description:
        "Patenmatch.de ermöglicht es, unkompliziert passende Angebote zu Pat:innenschaften zu finden und direkt an Organisationen vermittelt zu werden.",
    },
    {
      name: "Zentrale Anlaufstelle",
      description:
        "Durch die Bündelung vieler Patenschaftsorganisationen auf einer Plattform bildet patenmatch.de die zentrale Anlaufstelle für Pat:innenschaften deutschlandweit.",
    },
    {
      name: "Gemeinnützig & kostenlos",
      description:
        "patenmatch.de ist wird als gemeinnützige und kostenlose Plattform von der ProjectTogether gGmbH initiiert und entwickelt.",
    },
    {
      name: "Outreachkanal",
      description:
        "Organisationen erhalten durch die Plattform einen zusätzlichen Kanal, um mit Menschen direkt in Kontakt zu treten.",
    },
  ]

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6  lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-center text-3xl font-bold tracking-tight sm:text-4xl">
              TODO: Slogan
            </h2>
            <div className="text-center text-lg leading-8">
              <div className="h-8" />
              <p>
                Pat:innenschaften sind ein zentraler Baustein des Ankommens für
                Geflüchtete in Deutschland. Oft fällt jedoch die Suche und
                Auswahl der richtigen Organisation schwer.
              </p>
              <div className="h-2" />
              <p>
                Wir möchten interessierte Menschen und
                Patenschaftsorganisationen niedrigschwellig zusammenbringen.
              </p>
              <div className="h-8" />
              <div className="flex justify-center">
                <button
                  type="button"
                  className="inline-flex w-full items-center justify-center rounded-md border border-transparent bg-slate-600 py-3 px-5 text-base font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 sm:w-auto"
                >
                  Organisation registrieren
                </button>
              </div>
              <div className="h-4" />
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <div className="mx-auto max-w-3xl text-center">
              <h2 className="text-3xl font-bold tracking-tight sm:text-4xl">
                TODO: All-in-one platform
              </h2>
              <p className="mx-auto mt-4 max-w-xl text-lg leading-8">
                TODO: Quia est qui aut velit exercitationem repudiandae
                voluptatem facilis. Neque est debitis dolor facilis ab amet.
              </p>
            </div>
            <dl className="mt-12 grid grid-cols-1 gap-12 sm:grid-cols-1 sm:gap-x-6 lg:grid-cols-2 lg:gap-x-8">
              {features.map((feature) => (
                <div key={feature.name} className="relative">
                  <dt>
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      fill="none"
                      viewBox="0 0 24 24"
                      strokeWidth={1.5}
                      stroke="currentColor"
                      className="absolute mt-1 h-6 w-6 text-slate-600"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M4.5 12.75l6 6 9-13.5"
                      />
                    </svg>

                    <p className="ml-10 text-lg font-semibold leading-8 text-gray-900">
                      {feature.name}
                    </p>
                  </dt>
                  <dd className="mt-2 ml-10 text-base leading-7 text-gray-600">
                    {feature.description}
                  </dd>
                </div>
              ))}
            </dl>
            <div className="h-8" />
            <div className="flex justify-center">
              <button
                type="button"
                className="inline-flex w-full items-center justify-center rounded-md border border-transparent bg-slate-600 py-3 px-5 text-base font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 sm:w-auto"
              >
                Werde Teil der Community
              </button>
            </div>
            <div className="h-4" />
          </Section>
          <div className="h-4" />
          <Section>
            <div className="mx-auto max-w-3xl text-center">
              <h2 className="text-3xl font-bold tracking-tight sm:text-4xl">
                So einfach geht's
              </h2>
              <div className="h-6" />

              {/* <p className="mx-auto mt-4 max-w-xl text-lg leading-8">
                Quia est qui aut velit exercitationem repudiandae voluptatem
                facilis. Neque est debitis dolor facilis ab amet.
              </p> */}
            </div>
            <div className="divide-y divide-gray-200">
              <div className="flex items-center">
                <svg
                  xmlns="http://www.w3.org/2000/svg"
                  fill="none"
                  viewBox="0 0 24 24"
                  strokeWidth={1.5}
                  stroke="currentColor"
                  className="h-6 w-6"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125M18 14v4.75A2.25 2.25 0 0115.75 21H5.25A2.25 2.25 0 013 18.75V8.25A2.25 2.25 0 015.25 6H10"
                  />
                </svg>

                <p className="py-6 px-4 sm:px-6">
                  Registriere deine Organisation in weniger als 5 Minuten
                </p>
              </div>
              <div className="flex items-center">
                <svg
                  xmlns="http://www.w3.org/2000/svg"
                  fill="none"
                  viewBox="0 0 24 24"
                  strokeWidth={1.5}
                  stroke="currentColor"
                  className="h-6 w-6"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M21.75 6.75v10.5a2.25 2.25 0 01-2.25 2.25h-15a2.25 2.25 0 01-2.25-2.25V6.75m19.5 0A2.25 2.25 0 0019.5 4.5h-15a2.25 2.25 0 00-2.25 2.25m19.5 0v.243a2.25 2.25 0 01-1.07 1.916l-7.5 4.615a2.25 2.25 0 01-2.36 0L3.32 8.91a2.25 2.25 0 01-1.07-1.916V6.75"
                  />
                </svg>

                <p className="py-6 px-4 sm:px-6">
                  Du bekommst interessierte Personen unkompliziert per E-Mail
                  vermittelt
                </p>
              </div>
              <div className="flex items-center">
                <svg
                  xmlns="http://www.w3.org/2000/svg"
                  fill="none"
                  viewBox="0 0 24 24"
                  strokeWidth={1.5}
                  stroke="currentColor"
                  className="h-6 w-6"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M18 18.72a9.094 9.094 0 003.741-.479 3 3 0 00-4.682-2.72m.94 3.198l.001.031c0 .225-.012.447-.037.666A11.944 11.944 0 0112 21c-2.17 0-4.207-.576-5.963-1.584A6.062 6.062 0 016 18.719m12 0a5.971 5.971 0 00-.941-3.197m0 0A5.995 5.995 0 0012 12.75a5.995 5.995 0 00-5.058 2.772m0 0a3 3 0 00-4.681 2.72 8.986 8.986 0 003.74.477m.94-3.197a5.971 5.971 0 00-.94 3.197M15 6.75a3 3 0 11-6 0 3 3 0 016 0zm6 3a2.25 2.25 0 11-4.5 0 2.25 2.25 0 014.5 0zm-13.5 0a2.25 2.25 0 11-4.5 0 2.25 2.25 0 014.5 0z"
                  />
                </svg>

                <p className="py-6 px-4 sm:px-6">
                  Du nimmst Kontakt zu den Personen auf und nimmst sie in euren
                  Prozess auf
                </p>
              </div>
            </div>

            <div className="h-8" />
            <div className="flex justify-center">
              <button
                type="button"
                className="inline-flex w-full items-center justify-center rounded-md border border-transparent bg-slate-600 py-3 px-5 text-base font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 sm:w-auto"
              >
                Werde Teil der Community
              </button>
            </div>
            <div className="h-4" />
          </Section>
          <div className="h-4" />
          <Section>
            <h2 className="text-center text-3xl font-bold tracking-tight sm:text-4xl">
              Erzähle gerne anderen Organisationen von Patenmatch und erweitere
              die Community
            </h2>
            <blockquote className="mt-12 md:flex md:flex-grow md:flex-col">
              <div className="relative text-lg font-medium text-slate-800 md:flex-grow">
                <svg
                  className="absolute top-0 left-0 h-8 w-8 -translate-x-3 -translate-y-2 transform text-slate-300"
                  fill="currentColor"
                  viewBox="0 0 32 32"
                  aria-hidden="true"
                >
                  <path d="M9.352 4C4.456 7.456 1 13.12 1 19.36c0 5.088 3.072 8.064 6.624 8.064 3.36 0 5.856-2.688 5.856-5.856 0-3.168-2.208-5.472-5.088-5.472-.576 0-1.344.096-1.536.192.48-3.264 3.552-7.104 6.624-9.024L9.352 4zm16.512 0c-4.8 3.456-8.256 9.12-8.256 15.36 0 5.088 3.072 8.064 6.624 8.064 3.264 0 5.856-2.688 5.856-5.856 0-3.168-2.304-5.472-5.184-5.472-.576 0-1.248.096-1.44.192.48-3.264 3.456-7.104 6.528-9.024L25.864 4z" />
                </svg>
                <p className="relative">
                  Patenmatch.de ist ein nützlicher zusätzlicher Kanal, über den
                  Geflüchtete Gesuche an uns senden können. Die Plattform macht
                  es uns leicht, Kontakt mit Geflüchteten, die in unserer Stadt
                  eine Patenschaft suchen, aufzunehmen
                </p>
              </div>
              <footer className="mt-8">
                <div className="flex items-start">
                  <div>
                    <div className="text-base font-medium text-slate-500">
                      Willma Freiwilligenagentur
                    </div>
                    <div className="text-base font-medium text-slate-400">
                      Friedrichshain-Kreuzberg
                    </div>
                  </div>
                </div>
              </footer>
            </blockquote>
          </Section>
          <div className="h-4" />
          <Section>
            <h2 className="text-center text-3xl font-bold tracking-tight sm:text-4xl">
              Häufig gestellte Fragen
            </h2>
            <div className="h-6" />
            <Faq faq_list={faq_list}></Faq>
          </Section>
        </div>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-8 lg:px-8">
          <main className="space-y-2 lg:col-span-12 xl:col-span-6"></main>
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

export default LocalsInfo
