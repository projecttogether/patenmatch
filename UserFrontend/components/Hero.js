import { SmallContainer } from "@/components/Container";
import backgroundImage from "@/public/header.webp";
import Image from "next/image";
import Link from "next/link";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { useTranslation } from "next-i18next";

export const Hero = () => {
  const { t } = useTranslation("common");
  return (
    <>
      <section
        id="hero"
        aria-label="Hero"
        className="relative bg-slate-200 pb-12"
      >
        <SmallContainer className="grid grid-cols-1 items-center justify-center gap-6 py-16 md:grid-cols-5">
          <div className="pb-6 sm:px-6 md:col-span-3 md:pb-32 lg:px-0 lg:pt-16 lg:pb-16">
            <div className="mx-auto lg:mx-0">
              <div className="hidden sm:mt-10 sm:flex">
                <div className="relative rounded-full py-1 px-3 text-sm leading-6 text-slate-600 ring-1 ring-slate-900/20 hover:ring-slate-900/30">
                  {t("index.hero.register_organization")}{" "}
                  <StaticI18nLink
                    href="/register-organization"
                    className="ml-1 whitespace-nowrap font-semibold text-slate-900"
                  >
                    <span className="absolute inset-0" aria-hidden="true" />
                    {t("learn_more")} <span aria-hidden="true">&rarr;</span>
                  </StaticI18nLink>
                </div>
              </div>
              <h1 className="text-5xl font-bold tracking-tight text-slate-900 sm:mt-10 sm:text-6xl">
                {t("index.hero.title_text")}
              </h1>
              <p className="mt-6 text-lg leading-8 text-slate-600">
                {t("index.hero.description_text")}
              </p>
              <div className="mt-10 flex flex-col items-start gap-y-4 sm:flex-row sm:items-center sm:gap-x-6">
                <StaticI18nLink
                  href="/find-local"
                  className="rounded-md bg-slate-700 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-700/80"
                >
                  {t("find_tandem_partner")}
                </StaticI18nLink>
                <StaticI18nLink
                  href="/become-local"
                  className="rounded-md bg-slate-500 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-500/80"
                >
                  {t("become_tandem_partner")}
                </StaticI18nLink>
                <StaticI18nLink
                  href="/#explanation"
                  className="text-sm font-semibold leading-6 text-slate-900"
                >
                  {t("learn_more")} <span aria-hidden="true">→</span>
                </StaticI18nLink>
              </div>
            </div>
          </div>
          <div className="col-span-1 md:col-span-2">
            <Image
              src={backgroundImage}
              alt="Product screenshot"
              className="mx-auto w-full max-w-md rounded-lg object-cover shadow-lg md:max-w-none"
              unoptimized
              priority
            />
          </div>
        </SmallContainer>
      </section>
    </>
  );
};
