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
    searchArgs.zip_code || "10179"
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
