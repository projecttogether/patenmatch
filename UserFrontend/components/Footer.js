import Link from "next/link";

import { useTranslation } from "next-i18next";

import { StaticI18nLink } from "@/components/StaticI18nLink";
import { PatenmatchLogo } from "@/ui/logo";
import { SmallContainer } from "@/components/Container";

export const Footer = () => {
  const { t } = useTranslation("common");

  return (
    <footer className="mx-auto w-full max-w-7xl sm:pb-16">
      <SmallContainer className="flex w-full flex-col items-start justify-between py-4 lg:flex-row">
        <div className="flex items-center space-x-2">
          <PatenmatchLogo className="h-5 w-5" />
          <h3 className="select-none text-2xl font-semibold text-slate-500">
            Patenmatch.de
          </h3>
        </div>
        <div className="flex flex-col space-y-2 pt-6 font-medium lg:flex-row lg:space-y-0 lg:space-x-8 lg:pt-0 rtl:lg:space-x-reverse">
          <StaticI18nLink href="/register-organization">
            {t("menu.register_organization")}
          </StaticI18nLink>
          <StaticI18nLink href="/privacy">
            {t("footer.privacy_policy")}
          </StaticI18nLink>
          <Link href="https://projecttogether.org/impressum">
            {t("footer.legal_notice")}
          </Link>
        </div>
      </SmallContainer>
      <hr />
      <SmallContainer className="py-4 text-sm text-gray-600 ">
        <p>
          {t("footer.provided_by1")}&nbsp;
          <Link href="https://projecttogether.org/">
            <span className="cursor-pointer text-slate-500">
              ProjectTogether
            </span>
          </Link>
          . {t("footer.provided_by2")}
        </p>
      </SmallContainer>
    </footer>
  );
};
