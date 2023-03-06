import { SmallContainer } from "@/components/Container";
import backgroundImage from "@/public/header.webp";
import Image from "next/image";
import Link from "next/link";
import { StaticI18nLink } from "@/components/StaticI18nLink";
export const Hero = () => {
  return (
    <>
      <section
        id="hero"
        aria-label="Hero"
        className="relative bg-slate-200 pb-12"
      >
        <SmallContainer className="grid grid-cols-1 items-center justify-center gap-6 py-16 md:grid-cols-5">
          <div className="px-6 pt-10 pb-12 sm:pb-32 md:col-span-3 lg:px-0 lg:pt-16 lg:pb-16">
            <div className="mx-auto lg:mx-0">
              <div className="hidden sm:mt-10 sm:flex">
                <div className="relative rounded-full py-1 px-3 text-sm leading-6 text-slate-600 ring-1 ring-slate-900/20 hover:ring-slate-900/30">
                  Wie du deine Organisation registrieren kannst{" "}
                  <StaticI18nLink
                    href="/register-organization"
                    className="ml-1 whitespace-nowrap font-semibold text-slate-900"
                  >
                    <span className="absolute inset-0" aria-hidden="true" />
                    Mehr erfahren <span aria-hidden="true">&rarr;</span>
                  </StaticI18nLink>
                </div>
              </div>
              <h1 className="text-4xl font-bold tracking-tight text-slate-900 sm:mt-10 sm:text-6xl">
                Gemeinsam mehr erreichen
              </h1>
              <p className="mt-6 text-lg leading-8 text-slate-600">
                Entdecke Patenschaftsprogramme und finde Unterstützung in deiner
                Region, Patenmatch vermittelt dich weiter.
              </p>
              <div className="mt-10 flex flex-col items-start gap-y-4 sm:flex-row sm:items-center sm:gap-x-6">
                <StaticI18nLink
                  href="/find-local"
                  className="rounded-md bg-slate-700 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-700/80"
                >
                  Pat:in finden
                </StaticI18nLink>
                <StaticI18nLink
                  href="/become-local"
                  className="rounded-md bg-slate-500 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-500/80"
                >
                  Pat:in werden
                </StaticI18nLink>
                <StaticI18nLink
                  href="/#explanation"
                  className="text-sm font-semibold leading-6 text-slate-900"
                >
                  Mehr erfahren <span aria-hidden="true">→</span>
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
