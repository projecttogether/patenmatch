import { useEffect, useState } from "react";

import { useRouter } from "next/router";

import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";

import { Alert } from "@/components/Alert";
import { ContactForm } from "@/components/ContactForm";
import { Container } from "@/components/Container";
import { Faq } from "@/components/FAQ";
import { LogoGrid } from "@/components/LogoGrid";
import { Modal } from "@/components/Modal";
import { Progress } from "@/components/Progress";
import { Section } from "@/components/Section";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import logoGridImage1 from "@/public/orgs/1.webp";
import logoGridImage2 from "@/public/orgs/2.webp";
import logoGridImage3 from "@/public/orgs/3.webp";
import logoGridImage4 from "@/public/orgs/4.webp";
import logoGridImage5 from "@/public/orgs/5.webp";
import logoGridImage6 from "@/public/orgs/6.webp";

const HeroImage = ({ children }) => {
  return (
    <div className=" h-80 overflow-hidden rounded-t-md bg-hero bg-cover ">
      <div className="flex h-full w-full items-center justify-center bg-gradient-to-b from-slate-500">
        <h1 className="p-10 text-center text-5xl font-semibold tracking-tight text-white sm:text-7xl ">
          {children}
        </h1>
      </div>
    </div>
  );
};

const Homepage = ({ targetGroupsFallback, API_URL }) => {
  const { t, i18n } = useTranslation("common");

  const router = useRouter();
  const matchFound = router.query?.match_found;

  const [data, setData] = useState(null);
  const [isLoading, setLoading] = useState(false);

  useEffect(() => {
    setLoading(true);
    fetch(`${API_URL}/v1/target_group?language=${i18n.language}`)
      .then((res) => res.json())
      .then((data) => {
        setData(data);
        setLoading(false);
      });
  }, [i18n.language, API_URL]);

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
  };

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
          t={t}
        ></Modal>
      )}
      <Container>
        <div className="mx-auto flex max-w-full flex-col items-start justify-center border-gray-200  dark:border-gray-700">
          <div className="h-4" />
          <Section padding={false}>
            <HeroImage>{t("headline")}</HeroImage>
            <div className="px-8 py-8">
              <h4 className="break-words text-3xl font-medium text-slate-700">
                {t("subtitle")}
              </h4>
              <div className="h-6" />
              <p className="text-base leading-7 text-slate-700">
                {t("tandem_description")}
              </p>
              <div className="h-12" />
              <h4 className="text-3xl font-medium ">
                {t("how_works.heading")}
              </h4>
              <div className="h-6" />
              <ol className="list-outside list-decimal text-base leading-7 ltr:ml-4 rtl:mr-4">
                <li>{t("how_works.one")}</li>
                <li>{t("how_works.two")}</li>
                <li>{t("how_works.three")}</li>
              </ol>

              {i18n.language === "de" && (
                <Alert className="mt-8" text={t("language_notice")} />
              )}
            </div>
          </Section>
          <div className="h-4" />
          <Section>
            <h2 id="matching" className="text-3xl font-medium">
              {t("match_query.heading")}
            </h2>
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
            <h4 className="text-3xl font-medium">
              {t("about_section.header")}
            </h4>
            <div className="h-4" />
            <Faq faq_list={faq_list} />
          </Section>
          <div className="h-4" />
          <Section>
            <h4 className="break-words text-3xl font-medium">
              {t("tandem_organizations_section.header")}
            </h4>
            <div className="h-4" />
            <LogoGrid
              logoPaths={[
                logoGridImage1,
                logoGridImage2,
                logoGridImage3,
                logoGridImage4,
                logoGridImage5,
                logoGridImage6,
              ]}
            />
            <p className="text-base">
              {t("tandem_organizations_section.more")}
            </p>
          </Section>
        </div>
      </Container>
    </main>
  );
};

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
});

export async function getStaticProps(context) {
  const API_URL = process.env.NEXT_PUBLIC_API_URL;
  const res = await fetch(`${API_URL}/v1/target_group`);
  const targetGroupsFallback = await res.json();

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
  };
}

export default Homepage;
