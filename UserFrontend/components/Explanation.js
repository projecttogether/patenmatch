import Image from "next/image";

import { SmallContainer } from "@/components/Container";

import Image1 from "@/public/7.webp";
import Image2 from "@/public/6.webp";

import { useTranslation } from "next-i18next";

export const Explanation = () => {
  const { t } = useTranslation("common");
  return (
    <section
      id="explanation"
      aria-label="Explanation"
      className="py-20 sm:py-28"
    >
      <SmallContainer>
        <div className="mx-auto grid max-w-2xl grid-cols-1 gap-y-12 gap-x-8 lg:mx-0 lg:max-w-none lg:grid-cols-12 lg:gap-y-16">
          <div className="lg:col-span-7 lg:ml-auto lg:pt-4 lg:pl-4">
            <h2 className="mt-2 text-3xl font-bold tracking-tight sm:text-4xl">
              {t("index.explanation.which_problem.title")}
            </h2>
            <p className="mt-6 text-lg leading-8">
              {t("index.explanation.which_problem.text")}
            </p>
          </div>
          <div className="flex items-center justify-center lg:order-first lg:col-span-5 lg:justify-start">
            <Image
              src={Image1}
              alt="Product screenshot"
              className="h-full w-[24rem] rounded-lg object-cover shadow-lg lg:w-full"
              unoptimized
            />
          </div>
          <div className="lg:col-span-7 lg:ml-auto lg:pt-4 lg:pl-4">
            <h2 className="mt-2 text-3xl font-bold tracking-tight sm:text-4xl">
              {t("index.explanation.what_is.title")}
            </h2>
            <p className="mt-6 text-lg leading-8">
              {t("index.explanation.what_is.text")}
            </p>
          </div>
          <div className="flex items-center justify-center lg:col-span-5 lg:justify-end">
            <Image
              src={Image2}
              alt="Product screenshot"
              className="h-full w-[24rem] rounded-lg object-cover shadow-lg lg:w-full"
              unoptimized
            />
          </div>
        </div>
      </SmallContainer>
    </section>
  );
};
