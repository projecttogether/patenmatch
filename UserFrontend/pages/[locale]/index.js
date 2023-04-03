import Head from "next/head";

import { serverSideTranslations } from "next-i18next/serverSideTranslations";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";

import { Navbar } from "@/components/Navbar";
import { Hero } from "@/components/Hero";
import { Explanation } from "@/components/Explanation";
import { Features } from "@/components/Features";
import { Process } from "@/components/Process";
import { Testimonial } from "@/components/Testimonial";
import { Footer } from "@/components/Footer";
import { LogoGrid } from "@/components/LogoGrid";
import { ContactSection } from "@/components/ContactSection";
import { FAQ } from "@/components/FAQ";

function OrganizedPage() {
  return (
    <>
      <Head>
        <title>Patenmatch</title>
        <meta name="description" content="Patenmatch description." />
      </Head>
      <Navbar />
      <main>
        <Hero />
        <Explanation />
        <Features />
        <Process />
        <LogoGrid />
        <Testimonial />
        <FAQ />
        <ContactSection />
      </main>
      <Footer />
    </>
  );
}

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

export default OrganizedPage;
