import Link from "next/link";
import Head from "next/head";

import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";

import { SmallContainer } from "@/components/Container";
import { Footer } from "@/components/Footer";
import { Navbar } from "@/components/Navbar";
import { Testimonial } from "@/components/Testimonial";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import { CheckIcon, GroupIcon, MailIcon, PenPaperIcon } from "@/ui/icon";

import Image from "next/image";
import Image1 from "@/public/2.webp";

const LocalsInfo = () => {
  const { t, i18n } = useTranslation("common");

  return (
    <>
      <Head>
        <title>Patenmatch</title>
        <meta name="description" content="Patenmatch description." />
      </Head>
      <Navbar />
      <main dir={i18n.dir(i18n.language)}>
        <Hero />
        <Features />
        <Process />
        <Testimonial />
      </main>
      <Footer />
    </>
  );
};

const Hero = () => {
  const { t } = useTranslation("common");
  return (
    <section id="hero" aria-label="Hero" className="bg-slate-200 ">
      <SmallContainer>
        <div className="grid grid-cols-1 items-center justify-center gap-6 py-16 md:grid-cols-5">
          <div className="col-span-1 max-w-xl md:col-span-3">
            <h4 className="break-words text-3xl font-bold sm:text-4xl">
              Werde Teil des deutschlandweiten Patenschaftsnetzwerks
            </h4>

            <p className="pt-6">
              Pat:innenschaften sind ein zentraler Baustein des Ankommens für
              Geflüchtete in Deutschland. Oft fällt jedoch die Suche und Auswahl
              der richtigen Organisation schwer.
            </p>
            <p className="pt-2">
              Wir möchten interessierte Menschen und
              Pat:innenschaftsorganisationen niedrigschwellig zusammenbringen.
            </p>
            <div className="mt-10 flex items-center gap-x-6">
              <a
                href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=Patenmatch.de"
                className="rounded-md bg-slate-700 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-700/80"
              >
                Organisation registrieren
              </a>
              <StaticI18nLink
                href="/register-organization/#features"
                className="text-sm font-semibold leading-6 text-gray-900"
              >
                Mehr erfahren <span aria-hidden="true">→</span>
              </StaticI18nLink>
            </div>
          </div>
          <div className="col-span-1 md:col-span-2">
            <Image
              src={Image1}
              alt="Product screenshot"
              className="mx-auto w-full max-w-md rounded-lg object-cover shadow-lg md:max-w-none"
              unoptimized
              priority
            />
          </div>
        </div>
      </SmallContainer>
    </section>
  );
};

const Features = () => {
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
    <section id="features" aria-label="Features">
      <SmallContainer className="py-16">
        <div className="mx-auto max-w-3xl">
          <h2 className="break-words text-center text-3xl font-bold sm:text-4xl">
            Warum du bei Patenmatch.de dabei sein solltest
          </h2>
          <p className="mx-auto mt-4 max-w-xl text-center text-lg leading-8">
            Patenmatch.de bietet sowohl für Geflüchtete als auch für
            Organisationen unterschiedliche Vorteile an.
          </p>
        </div>
        <div className="mx-auto max-w-5xl">
          <dl className="mt-12 grid grid-cols-1 gap-12 sm:grid-cols-1 sm:gap-x-6 lg:grid-cols-2 lg:gap-x-8">
            {features.map((feature) => (
              <div key={feature.name} className="relative">
                <dt>
                  <CheckIcon className="absolute mt-1 h-6 w-6 text-slate-600" />
                  <p className="ml-10 text-lg font-semibold leading-8 text-gray-900">
                    {feature.name}
                  </p>
                </dt>
                <dd className="mt-2 ml-10 break-words text-base leading-7 text-gray-600">
                  {feature.description}
                </dd>
              </div>
            ))}
          </dl>
        </div>
      </SmallContainer>
    </section>
  );
};

const Process = () => {
  return (
    <section id="process" aria-label="Process" className="bg-slate-800">
      <SmallContainer className="py-10 text-center sm:py-16">
        <h2 className="text-3xl font-bold text-white sm:text-4xl">
          So einfach geht&apos;s
        </h2>
        <div className="mx-auto max-w-3xl divide-y divide-slate-200/20 py-6 text-white">
          <div className="flex items-center">
            <PenPaperIcon className="h-6 w-6 flex-none" />
            <p className="py-6 px-4 sm:px-6">
              Registriere deine Organisation in weniger als 5 Minuten
            </p>
          </div>
          <div className="flex items-center">
            <MailIcon className="h-6 w-6 flex-none" />
            <p className="py-6 px-4 sm:px-6">
              Du bekommst interessierte Personen unkompliziert per E-Mail
              vermittelt
            </p>
          </div>
          <div className="flex items-center">
            <GroupIcon className="h-6 w-6 flex-none" />
            <p className="py-6 px-4 sm:px-6">
              Du nimmst Kontakt zu den Personen auf und nimmst sie in euren
              Prozess auf
            </p>
          </div>
        </div>
        <Link
          href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=Patenmatch.de"
          className="rounded-md bg-slate-100 px-3.5 py-2.5 text-sm font-semibold text-slate-800 shadow-sm hover:bg-slate-100/80"
        >
          Werde Teil der Community
        </Link>
      </SmallContainer>
    </section>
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
