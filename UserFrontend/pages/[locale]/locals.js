import { useState } from "react";

import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";
import useSWR from "swr";

import { Container } from "@/components/Container";
import { OrganizationCard } from "@/components/organization/OrganizationCard";
import { OrganizationPageSearch } from "@/components/organization/OrganizationSearch";
import { Section } from "@/components/Section";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import { LoadingSpinner } from "@/ui/spinner";

const localsData = [
  {
    id: "0",
    name: "Balu und du",
    logo_url: "/orgs/1.webp",
    info_text:
      "'Balu und du' ist eine bundesweite Patenschaftsorganisation, die sich darauf konzentriert, Grundschulkinder im außerschulischen Bereich zu fördern. Durch persönliche Zugewandtheit und aktive Freizeitgestaltung unterstützen die Paten Kinder dabei, sich in unserer Gesellschaft zu entwickeln und zu lernen, wie man die Herausforderungen des Alltags erfolgreich meistern kann. Mit 'Balu und du' können Sie einen wichtigen Beitrag dazu leisten, Kinder auf ihrem Weg zu einer erfolgreichen Zukunft zu unterstützen. Werden Sie jetzt Pate und helfen Sie einem Kind dabei, sein volles Potenzial zu entfalten.",
    website_url: "https://www.balu-und-du.de/",
    address: 10179,
    target_groups: [0, 2, 4],
  },
  {
    id: "1",
    name: "biffy berlin",
    logo_url: "/orgs/2.webp",
    info_text:
      "'biffy Berlin' ist eine Patenschaftsorganisation, die Kinder und Jugendliche dabei unterstützt, sich zu selbstbewussten Persönlichkeiten zu entwickeln. Durch Vermittlung von freiwillig engagierten Erwachsenen, die Zeit und Zuwendung schenken, bauen Patenkind und Pate eine lebendige 1-zu-1 Beziehung auf. Unsere Koordinator*innen begleiten die Patenschaften und bieten Workshops, Gruppentreffen und individuelle Beratung an. Werden Sie jetzt Pate bei 'biffy Berlin' und unterstützen Sie Kinder und Jugendliche dabei, ihr volles Potenzial zu entfalten.",
    website_url: "https://www.biffy-berlin.de/",
    address: 10179,
    target_groups: [1, 3, 5],
  },
  {
    id: "2",
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo_url: "/orgs/3.webp",
    info_text:
      "Die 'Bundesarbeitsgemeinschaft Seniorenbüros' ist eine Patenschaftsorganisation, die sich auf die Förderung des bürgerschaftlichen Engagements älterer Menschen konzentriert. Durch Vermittlung von Engagement im lokalen Umfeld und die Organisation eigener Projekte, sowie Begleitung und Qualifizierung, schaffen sie angemessene Rahmenbedingungen für Senioren. Werden Sie jetzt Pate und unterstützen Sie ältere Menschen dabei, sich aktiv am gesellschaftlichen Leben zu beteiligen.",
    website_url: "https://seniorenbueros.org/",
    address: 12001,
    target_groups: [1, 2, 3, 4, 5],
  },
];

// This code fetches data from an API and displays it in a card format.
// The user can search for organizations by zip code.
// The API URL is passed in as a prop.

const OrganizationPage = ({ API_URL, HCAPTCHA_KEY }) => {
  const { t, i18n } = useTranslation("common");

  const [searchArgs, setSearchArgs] = useState({
    zip_code: "",
    multiSelectTargetGroup: [],
  });

  const url = `${API_URL}/v1/locals/match_results?zip_code=${
    searchArgs.zip_code || "23564"
  }${
    searchArgs.multiSelectTargetGroup
      .map((target_group) => "&target_group=" + target_group)
      .join("") || ""
  }`;

  const { data: organizations, isValidating } = useSWR(
    url,
    (...args) =>
      fetch(...args).then((res) => {
        if (!res.ok) {
          const error = new Error(res.statusText);
          error.info = res.json();
          error.status = res.status;
          throw error;
        }
        return res.json();
      }),
    { revalidateIfStale: false, revalidateOnFocus: false },
  );

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-3xl font-bold sm:text-4xl">
              {t("locals_matching.heading")}
            </h2>
            <div className="h-2" />
            <OrganizationPageSearch
              onSubmit={(newSearchArgs) => {
                setSearchArgs(newSearchArgs);
              }}
              API_URL={API_URL}
            />
          </Section>
        </div>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
          <main className="col-span-12 space-y-2">
            {isValidating && (
              <div className="flex justify-center my-5">
                <LoadingSpinner className="text-slate-600 h-10 w-10" />
              </div>
            )}
            {organizations && organizations?.length !== 0
              ? organizations.map((org) => {
                  return (
                    <OrganizationCard
                      key={org.id}
                      org={org}
                      API_URL={API_URL}
                      HCAPTCHA_KEY={HCAPTCHA_KEY}
                      searchTargetGroups={searchArgs.multiSelectTargetGroup}
                    />
                  );
                })
              : !isValidating && (
                  <Section>
                    <p>{t("locals_matching.no_results")}</p>
                  </Section>
                )}
          </main>
        </div>
      </Container>
    </main>
  );
};

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
});

export async function getStaticProps(ctx) {
  const API_URL = process.env.NEXT_PUBLIC_API_URL;
  const HCAPTCHA_KEY = process.env.NEXT_PUBLIC_HCAPTCHA_KEY;
  return {
    props: {
      ...(await serverSideTranslations(
        ctx?.params?.locale,
        ["common"],
        i18nextConfig,
      )),
      API_URL,
      HCAPTCHA_KEY,
    },
  };
}

export default OrganizationPage;
