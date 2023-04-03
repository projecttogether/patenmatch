import Image from "next/image";

import { useTranslation } from "next-i18next";

import { SmallContainer } from "@/components/Container";
import logoGridImage1 from "@/public/orgs/1.webp";
import logoGridImage2 from "@/public/orgs/2.webp";
import logoGridImage3 from "@/public/orgs/3.webp";
import logoGridImage4 from "@/public/orgs/4.webp";
import logoGridImage5 from "@/public/orgs/5.webp";
import logoGridImage6 from "@/public/orgs/6.webp";

export const LogoGrid = () => {
  const { t } = useTranslation("common");
  const logoPaths = [
    logoGridImage1,
    logoGridImage2,
    logoGridImage3,
    logoGridImage4,
    logoGridImage5,
    logoGridImage6,
  ];

  return (
    <section id="logo-grid" aria-label="Logo Grid" className="pt-10 sm:pt-16">
      <SmallContainer className="py-10 sm:py-16">
        <div className="flex w-full justify-center">
          <h2 className="text-2xl font-semibold leading-8 text-gray-900 sm:text-3xl">
            {t("index.logo_grid.title")}
          </h2>
        </div>
        <div className="mx-auto mt-16 grid grid-cols-4 items-center gap-x-8 gap-y-10 sm:grid-cols-6 sm:gap-x-16 lg:mx-0">
          {logoPaths.map((logoPath, index) => {
            return (
              <Image
                key={index}
                src={logoPath}
                alt="Patenmatch Logo"
                className="col-span-2 max-h-20 w-full object-contain object-center lg:col-span-1"
                unoptimized
              />
            );
          })}
        </div>
      </SmallContainer>
    </section>
  );
};
