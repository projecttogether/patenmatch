import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";

import { useRouter } from "next/router";

import Head from "next/head";
import { Navbar } from "@/components/Navbar";
import { SmallContainer } from "@/components/Container";
import { Footer } from "@/components/Footer";
import { ContactForm } from "@/components/ContactForm";
import { Modal } from "@/components/Modal";
import Image from "next/image";
import Image1 from "@/public/3.webp";

const FindPartnerPage = () => {
  return (
    <>
      <Head>
        <title>Patenmatch</title>
        <meta name="description" content="Patenmatch description." />
      </Head>
      <Navbar />
      <main>
        <Hero />
        <ContactFormSection />
      </main>
      <Footer />
    </>
  );
};

const Hero = () => {
  const { t } = useTranslation("common");
  return (
    <section id="explanation" aria-label="Explanation" className="bg-slate-200">
      <SmallContainer>
        <div className="grid grid-cols-1 items-center justify-center gap-6 py-16 md:grid-cols-5">
          <div className="col-span-1 max-w-xl md:col-span-3">
            <h4 className="break-words text-5xl font-bold sm:text-6xl">
              Für Neuankömmlinge
            </h4>

            <p className="pt-12 text-base ">
              {t("locals_matching.description")}
            </p>
          </div>
          <div className="col-span-1 md:col-span-2">
            <Image
              src={Image1}
              alt=""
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

const ContactFormSection = () => {
  const { t } = useTranslation("common");

  const router = useRouter();
  const matchFound = router.query?.match_found;

  return (
    <section className="bg-white">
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
        />
      )}
      <SmallContainer>
        <div className="mx-auto max-w-3xl py-10">
          <ContactForm />
        </div>
      </SmallContainer>
    </section>
  );
};

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
});

export async function getStaticProps(context) {
  return {
    props: {
      ...(await serverSideTranslations(
        context?.params?.locale,
        ["common"],
        i18nextConfig,
      )),
    },
  };
}

export default FindPartnerPage;
