import Image from "next/image";
import { SmallContainer } from "@/components/Container";
import backgroundImage from "@/public/8.webp";

import { useTranslation } from "next-i18next";

export const ContactSection = () => {
  const { t } = useTranslation("common");
  return (
    <section id="contact" aria-label="Contact" className="py-20 sm:py-28">
      <SmallContainer className="relative overflow-hidden bg-slate-800 shadow-lg sm:rounded-lg">
        <div className="relative mt-4 h-80 overflow-hidden rounded-lg bg-slate-600 md:absolute md:left-0 md:mt-0 md:h-full md:w-1/3 md:rounded-none lg:w-1/2">
          <Image
            className="h-full w-full object-cover"
            src={backgroundImage}
            alt=""
            unoptimized
          />
        </div>
        <div className="sm:py-18 relative mx-auto max-w-7xl py-12 lg:py-20 lg:px-8">
          <div className="pr-6 pl-6 md:ml-auto md:w-2/3 md:pl-16 lg:w-1/2 lg:pl-24 lg:pr-0 xl:pl-32">
            <p className="mt-2 text-3xl font-bold tracking-tight text-white sm:text-4xl">
              {t("index.contact.title")}
            </p>
            <p className="mt-6 text-base leading-7 text-gray-300">
              {t("index.contact.text")}
            </p>
            <div className="mt-8">
              <a
                href="mailto:patenmatch@projecttogether.org"
                className="inline-flex rounded-md bg-white/10 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-white/20"
              >
                {t("index.contact.cta")}
              </a>
            </div>
          </div>
        </div>
      </SmallContainer>
    </section>
  );
};
