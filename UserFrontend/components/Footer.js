import { useTranslation } from "next-i18next"
import Link from "next/link"
import { StaticI18nLink } from "./StaticI18nLink"

export default function Footer() {
  const { t } = useTranslation("common")

  return (
    <footer className="w-full pb-16">
      <div className=" flex grow flex-col justify-between pb-4 md:flex-row">
        <h3 className="text-2xl">patenmatch.de</h3>
        <div className="flex flex-col pt-4 md:flex-row md:space-x-4 md:pt-0 rtl:md:space-x-reverse">
          <Link href="https://projecttogether.typeform.com/to/u8HjaXjV?typeform-source=patenmatch.org">
            {t("footer.register_organization")}
          </Link>
          <StaticI18nLink href="/privacy">
            {t("footer.privacy_policy")}
          </StaticI18nLink>
          <Link href="https://projecttogether.org/impressum">
            {t("footer.legal_notice")}
          </Link>
        </div>
      </div>
      <hr />
      <div className="pt-4 md:max-w-md">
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
  )
}
