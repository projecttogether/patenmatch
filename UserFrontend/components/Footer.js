import Link from "next/link";

import { useTranslation } from "next-i18next";

import { StaticI18nLink } from "@/components/StaticI18nLink";
import { PatenmatchLogo } from "@/ui/logo";

export const Footer = () => {
  const { t } = useTranslation("common");

  return (
    <footer className="mx-auto w-full max-w-7xl pb-16">
      <div className="flex grow flex-col justify-between pb-8 md:flex-row">
        <div className="flex items-center space-x-2 rounded-lg">
          <PatenmatchLogo className="h-5 w-5" />
          <h3 className="select-none text-2xl font-semibold text-slate-500">
            Patenmatch.de
          </h3>
        </div>
        <div className="flex flex-col pt-4 font-medium md:flex-row md:space-x-8 md:pt-0 rtl:md:space-x-reverse">
          <StaticI18nLink href="/organizations">
            {t("menu.register_organization")}
          </StaticI18nLink>
          <StaticI18nLink href="/privacy">
            {t("footer.privacy_policy")}
          </StaticI18nLink>
          <Link href="https://projecttogether.org/impressum">
            {t("footer.legal_notice")}
          </Link>
        </div>
      </div>
      <hr />
      <div className="pt-8 text-sm text-gray-600 md:max-w-md">
        <p>
          {t("footer.provided_by1")}&nbsp;
          <Link href="https://projecttogether.org/">
            <span className="cursor-pointer text-slate-500">
              ProjectTogether
            </span>
          </Link>
          . {t("footer.provided_by2")}
        </p>
      </div>
    </footer>
  );
};
