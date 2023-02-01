import Link from "next/link";

import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";

import { Container } from "@/components/Container";
import { Faq } from "@/components/FAQ";
import { Section } from "@/components/Section";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import {
  CheckIcon,
  GroupIcon,
  MailIcon,
  PenPaperIcon,
  QuoteIcon,
} from "@/ui/icon";

const LocalsInfo = () => {
  const { t, i18n } = useTranslation("common");

  const faq_list = {
    ["Wer betreibt Patenmatch.de?"]: [
      "Betreibt wird Patenmatch von der gemeinnützigen Organisation ProjectTogether. Sie hat die Alliance4Ukraine initiiert: einen Zusammenschluss von über 500 zivilgesellschaftlichen Organisationen, Stiftungen, staatlichen Institutionen und Unternehmen. Die Alliance4Ukraine steht unter der Schirmherrschaft der Bundesministerin des Innern und für Heimat, Nancy Faeser, und der Beauftragten der Bundesregierung für Migration, Integration und Flüchtlinge, Reem Alabali Radovan. Patenmatch richtet sich ausdrücklich nicht nur an Menschen aus der Ukraine sondern an Menschen aus allen Herkunftsländern.",
    ],
    ["Wie viel Aufwand bedeutet Patenmatch.de für meine Pat:innenschaftsorganisation?"]:
      [
        "Die Registrierung dauert nur wenige Minuten. Danach beschränkt sich der Aufwand auf die Verarbeitung von Anfragen per E-Mail.",
        "So können sich die Organisationen auf ihre Kernkompetenz konzentrieren: Die Vermittlung von Pat:innenenschaften zwischen Menschen aus einer Region.",
      ],
    ["Ersetzt Patenmatch.de die bestehenden Kanäle zur Vermittlung von Geflüchteten?"]:
      [
        "Nein. Patenmatch.de ist ein zusätzlicher und unkomplizierter Kanal, über den Pat:innenschaftsorganisationen mit interessierten Geflüchteten digital in Kontakt kommen können.",
      ],
    ["Entstehen durch die Teilnahme Verpflichtungen oder Kosten?"]: [
      "Nein. Patenmatch.de ist und bleibt kostenlos und gemeinnützig. Die Teilnahme kann jederzeit unmittelbar widerrufen werden. Pat:innenschaftsorganisationen sind auch nicht verpflichtet, ein Gesuch in eine Pat:innenschaft zu vermitteln. Organisationen sollen lediglich auf ein Gesuch antworten – falls keine Kapazität besteht mit einer Absage.",
    ],
    ["Ist Patenmatch.de datenschutzkonform?"]: [
      "Ja. Die Sammlung, Speicherung und Weiterleitung personenbezogener Daten ist datenschutzkonform. Kontaktdaten von Geflüchteten werden lediglich temporär gespeichert und nach vier Wochen automatisch gelöscht.",
    ],
  };

  const features = [
    {
      name: "Angebotsvermittlung",
      description:
        "Patenmatch.de ermöglicht es, unkompliziert passende Angebote zu Pat:innenschaften zu finden und direkt an Organisationen vermittelt zu werden.",
    },
    {
      name: "Zentrale Anlaufstelle",
      description:
        "Durch die Bündelung vieler Pat:innenschaftsorganisationen auf einer Plattform bildet Patenmatch.de die zentrale Anlaufstelle für Pat:innenschaften deutschlandweit.",
    },
    {
      name: "Gemeinnützig & kostenlos",
      description:
        "Patenmatch.de wurde als gemeinnützige und kostenlose Plattform von der ProjectTogether gGmbH initiiert und entwickelt.",
    },
    {
      name: "Outreachkanal",
      description:
        "Organisationen erhalten durch die Plattform einen zusätzlichen Kanal, um mit Menschen direkt in Kontakt zu treten.",
    },
  ];

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6  lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="break-words text-center text-3xl font-bold sm:text-4xl">
              Werde jetzt Teil der deutschlandweiten Community von
              Pat:innenschaftsorganisationen
            </h2>
            <div className="break-words text-center text-lg leading-8">
              <div className="h-8" />
              <p>
                Pat:innenschaften sind ein zentraler Baustein des Ankommens für
                Geflüchtete in Deutschland. Oft fällt jedoch die Suche und
                Auswahl der richtigen Organisation schwer.
              </p>
              <div className="h-2" />
              <p>
                Wir möchten interessierte Menschen und
                Pat:innenschaftsorganisationen niedrigschwellig zusammenbringen.
              </p>
              <div className="h-8" />
              <div className="flex justify-center">
                <Link href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=Patenmatch.de">
                  <button
                    type="button"
                    className="inline-flex w-full items-center justify-center rounded-md border border-transparent bg-slate-600 py-3 px-5 text-base font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 sm:w-auto"
                  >
                    Organisation registrieren
                  </button>
                </Link>
              </div>
              <div className="h-4" />
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <div className="mx-auto max-w-3xl text-center">
              <h2 className="break-words text-3xl font-bold sm:text-4xl">
                Warum du bei Patenmatch.de dabei sein solltest
              </h2>
              <p className="mx-auto mt-4 max-w-xl text-lg leading-8">
                Patenmatch.de bietet sowohl für Geflüchtete als auch für
                Organisationen unterschiedliche Vorteile an.
              </p>
            </div>
            <dl className="mt-12 grid grid-cols-1 gap-12 sm:grid-cols-1 sm:gap-x-6 lg:grid-cols-2 lg:gap-x-8">
              {features.map((feature) => (
                <div key={feature.name} className="relative">
                  <dt>
                    <CheckIcon className="absolute mt-1 h-6 w-6 text-slate-600" />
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
            <div className="h-4" />
          </Section>
          <div className="h-4" />
          <Section>
            <div className="mx-auto max-w-3xl text-center">
              <h2 className="text-3xl font-bold  sm:text-4xl">
                So einfach geht&apos;s
              </h2>
              <div className="h-6" />
            </div>
            <div className="divide-y divide-gray-200">
              <div className="flex items-center">
                <PenPaperIcon className="h-6 w-6" />
                <p className="py-6 px-4 sm:px-6">
                  Registriere deine Organisation in weniger als 5 Minuten
                </p>
              </div>
              <div className="flex items-center">
                <MailIcon className="h-6 w-6" />
                <p className="py-6 px-4 sm:px-6">
                  Du bekommst interessierte Personen unkompliziert per E-Mail
                  vermittelt
                </p>
              </div>
              <div className="flex items-center">
                <GroupIcon className="h-6 w-6" />
                <p className="py-6 px-4 sm:px-6">
                  Du nimmst Kontakt zu den Personen auf und nimmst sie in euren
                  Prozess auf
                </p>
              </div>
            </div>

            <div className="h-8" />
            <div className="flex justify-center">
              <Link href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=Patenmatch.de">
                <button
                  type="button"
                  href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=Patenmatch.de"
                  className="inline-flex w-full items-center justify-center rounded-md bg-slate-600 py-3 px-5  font-medium text-white hover:bg-slate-700 sm:w-auto"
                >
                  Werde Teil der Community
                </button>
              </Link>
            </div>
            <div className="h-4" />
          </Section>
          <div className="h-4" />
          <Section>
            <h2 className="break-words text-center text-3xl font-bold sm:text-4xl">
              Erzähle gerne anderen Organisationen von Patenmatch und erweitere
              die Community
            </h2>
            <blockquote className="mt-12 md:flex font-medium md:flex-grow md:flex-col">
              <div className="relative text-lg text-slate-800 md:flex-grow">
                <QuoteIcon className="absolute top-0 left-0 h-8 w-8 -translate-x-3 -translate-y-2 transform text-slate-200" />
                <p className="relative">
                  Patenmatch.de ist ein nützlicher zusätzlicher Kanal, über den
                  Geflüchtete Gesuche an uns senden können. Die Plattform macht
                  es uns leicht, Kontakt mit Geflüchteten, die in unserer Stadt
                  eine Pat:innenschaft suchen, aufzunehmen
                </p>
              </div>
              <footer className="mt-8">
                <div className="flex items-start">
                  <div>
                    <div className="text-slate-500">
                      Willma Freiwilligenagentur
                    </div>
                    <div className="text-slate-400">
                      Friedrichshain-Kreuzberg
                    </div>
                  </div>
                </div>
              </footer>
            </blockquote>
          </Section>
          <div className="h-4" />
          <Section>
            <h2 className="text-center text-3xl font-bold  sm:text-4xl">
              Häufig gestellte Fragen
            </h2>
            <div className="h-6" />
            <Faq faq_list={faq_list}></Faq>
          </Section>
        </div>
        <div className="h-4" />
      </Container>
    </main>
  );
};

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
});

export const getStaticProps = async (ctx) => ({
  props: {
    ...(await serverSideTranslations(
      ctx?.params?.locale,
      ["common"],
      i18nextConfig,
    )),
  },
});

export default LocalsInfo;
