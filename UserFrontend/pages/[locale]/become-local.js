import { useState } from "react";

import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";
import useSWR from "swr";

import { SmallContainer } from "@/components/Container";
import Head from "next/head";
import { Navbar } from "@/components/Navbar";
import { OrganizationCard } from "@/components/organization/OrganizationCard";
import { OrganizationPageSearch } from "@/components/organization/OrganizationSearch";
import { Section } from "@/components/Section";
import { Footer } from "@/components/Footer";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import { LoadingSpinner } from "@/ui/spinner";
import Image from "next/image";

import Image1 from "@/public/5.webp";

// This code fetches data from an API and displays it in a card format.
// The user can search for organizations by zip code.
// The API URL is passed in as a prop.

const OrganizationPage = ({ API_URL }) => {
  function getMatchResultsUrl({
    zip_code = "10179",
    multiSelectTargetGroup = [],
  }) {
    const targetGroupQueryParams = multiSelectTargetGroup
      .map(
        (target_group) => `&target_group=${encodeURIComponent(target_group)}`,
      )
      .join("");
    return `${API_URL}/v1/locals/match_results?zip_code=${
      zip_code !== "" ? zip_code : "10179"
    }${targetGroupQueryParams}`;
  }

  async function fetchMatchResults(url) {
    const response = await fetch(url);
    if (!response.ok) {
      const error = new Error(
        `Failed to fetch data from ${url}. ${response.statusText}`,
      );
      error.info = await response.json();
      error.status = response.status;
      throw error;
    }
    return response.json();
  }

  const [searchArgs, setSearchArgs] = useState({
    zip_code: "",
    multiSelectTargetGroup: [],
  });

  const url = getMatchResultsUrl(searchArgs);

  const { data: organizations = [], isValidating } = useSWR(
    url,
    fetchMatchResults,
    {
      revalidateIfStale: false,
      revalidateOnFocus: false,
    },
  );

  return (
    <>
      <Head>
        <title>Patenmatch</title>
        <meta name="description" content="Patenmatch description." />
      </Head>
      <Navbar />
      <main>
        <Hero />
        <Search setSearchArgs={setSearchArgs} />
        <Results
          organizations={organizations}
          searchArgs={searchArgs}
          isValidating={isValidating}
        />
      </main>
      <Footer />
    </>
  );
};

const Search = ({ API_URL, setSearchArgs }) => {
  const { t } = useTranslation("common");
  return (
    <section className="bg-white">
      <SmallContainer className="mx-auto pt-8">
        <div className="mx-auto max-w-3xl">
          <OrganizationPageSearch
            onSubmit={(newSearchArgs) => {
              setSearchArgs(newSearchArgs);
              if (process.env.NEXT_PUBLIC_ENABLE_TRACKING === "True") {
                _paq?.push([
                  "FormAnalytics::trackFormSubmit",
                  document.getElementById("locals-search"),
                ]);
                _paq?.push([
                  "FormAnalytics::trackFormConversion",
                  document.getElementById("locals-search"),
                ]);
                _paq.push(["trackGoal", 2]);
              }
            }}
            API_URL={API_URL}
          />
        </div>
      </SmallContainer>
    </section>
  );
};

const Results = (props) => {
  const { t } = useTranslation("common");
  return (
    <section className="bg-white">
      <SmallContainer className="py-10">
        <div className="mx-auto max-w-3xl space-y-4">
          {props.isValidating && (
            <div className="my-5 flex justify-center">
              <LoadingSpinner className="h-10 w-10 text-slate-600" />
            </div>
          )}
          {props.organizations && props.organizations?.length !== 0
            ? props.organizations.map((org) => {
                return (
                  <OrganizationCard
                    key={org.id}
                    org={org}
                    API_URL={props.API_URL}
                    HCAPTCHA_KEY={props.HCAPTCHA_KEY}
                    searchTargetGroups={props.searchArgs.multiSelectTargetGroup}
                  />
                );
              })
            : !props.isValidating && (
                <Section className="ring-1 ring-slate-900/10">
                  <p>{t("locals_matching.no_results")}</p>
                </Section>
              )}
        </div>
      </SmallContainer>
    </section>
  );
};

const Hero = () => {
  const { t } = useTranslation("common");
  return (
    <section id="hero" aria-label="Hero" className="bg-slate-200">
      <SmallContainer>
        <div className="grid grid-cols-1 items-center justify-center gap-6 py-16 md:grid-cols-5">
          <div className="col-span-1 max-w-xl md:col-span-3">
            <h4 className="text-5xl font-bold sm:text-6xl">
              {t("locals_matching.heading")}
            </h4>

            <p className="pt-12 text-base ">
              {t("locals_matching.description")}
            </p>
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

{
  /* OLD -------
<main dir={i18n.dir(i18n.language)}>
        <Container>
          <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:max-w-7xl lg:px-8">
            <Section>
              <h4 className=" text-3xl font-bold sm:text-4xl">
                {t("locals_matching.heading")}
              </h4>
              <div className="h-4" />
              <p className="text-base leading-8">
                {t("locals_matching.description")}
              </p>
              <div className="h-8" />
              <h4 className="text-3xl font-bold ">{t("how_works.heading")}</h4>
              <div className="h-4" />
              <ol className="list-outside list-decimal text-base leading-7 ltr:ml-4 rtl:mr-4">
                <li>{t("locals_matching.how_works.1")}</li>
                <li>{t("locals_matching.how_works.2")}</li>
                <li>{t("locals_matching.how_works.3")}</li>
              </ol>
              <div className="h-6" />
              <OrganizationPageSearch
                onSubmit={(newSearchArgs) => {
                  setSearchArgs(newSearchArgs);
                  _paq?.push([
                    "FormAnalytics::trackFormSubmit",
                    document.getElementById("locals-search"),
                  ]);
                  _paq?.push([
                    "FormAnalytics::trackFormConversion",
                    document.getElementById("locals-search"),
                  ]);
                  _paq.push(["trackGoal", 2]);
                }}
                API_URL={API_URL}
              />
            </Section>
          </div>
          <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
            <main className="col-span-12 space-y-2">
              {isValidating && (
                <div className="my-5 flex justify-center">
                  <LoadingSpinner className="h-10 w-10 text-slate-600" />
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
      </main>*/
}
{
  /* <h4 className="text-3xl font-bold sm:text-4xl">
        {t("locals_matching.heading")}
      </h4>
      <div className="h-4" />
      <p className="text-base leading-8">{t("locals_matching.description")}</p>
      <div className="h-8" />
      <h4 className="text-3xl font-bold ">{t("how_works.heading")}</h4>
      <div className="h-4" />
      <ol className="list-outside list-decimal text-base leading-7 ltr:ml-4 rtl:mr-4">
        <li>{t("locals_matching.how_works.1")}</li>
        <li>{t("locals_matching.how_works.2")}</li>
        <li>{t("locals_matching.how_works.3")}</li>
      </ol>
      <div className="h-6" /> */
}
