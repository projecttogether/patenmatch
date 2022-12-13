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

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6  lg:max-w-7xl lg:px-8">
          <Section>
            <div className="text-center">
              <h4 className="text-center text-4xl font-medium">TODO: Slogan</h4>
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
                  className="inline-flex w-full justify-center rounded-md bg-slate-600 py-2 px-12 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 md:w-72"
                >
                  Organisation registrieren!
                </button>
              </div>
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="text-3xl font-medium ">Patenmatch ist </h4>
            <div className="h-2" />
            <ul className="list-outside list-disc text-sm ltr:ml-4 rtl:mr-4">
              <li>
                die unkomplizierte Möglichkeit für Menschen, die an
                Pat:innenschaften interessiert sind, passende Angebote zu finden
                und direkt an Organisationen vermittelt zu werden
              </li>
              <li>
                die zentrale Anlaufstelle für Pat:innenschaften deutschlandweit
              </li>
              <li>
                eine gemeinnützige und kostenlose Dienstleistung (initiiert und
                entwickelt von [ProjectTogether](https://projecttogether.org/))
              </li>
              <li>
                ein zusätzlicher Kanal für Organisationen um mit Menschen direkt
                in Kontakt zu kommen
              </li>
            </ul>
            <div className="h-6" />
            <div className="flex justify-center">
              <button
                type="button"
                className="inline-flex w-full justify-center rounded-md bg-slate-600 py-2 px-12 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 md:w-72"
              >
                Werde Teil der Community
              </button>
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="text-3xl font-medium">
              Erzähle gerne anderen Organisationen von Patenmatch und erweitere
              die Community
            </h4>
            <blockquote className="mt-6 md:flex md:flex-grow md:flex-col">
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
