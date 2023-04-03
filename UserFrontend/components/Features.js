import { SmallContainer } from "@/components/Container";
import { CheckCircleIcon } from "@/ui/icon";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { useTranslation } from "next-i18next";

export const Features = () => {
  const { t } = useTranslation("common");
  const user_flows = [
    {
      title: t("index.features.find_tandem.title"),
      id: "user_find_local",
      href: "/find-local",
      features: [
        t("index.features.find_tandem.features.1"),
        t("index.features.find_tandem.features.2"),
        t("index.features.find_tandem.features.3"),
        t("index.features.find_tandem.features.4"),
      ],
      cta_text: t("find_tandem_partner"),
    },
    {
      title: t("index.features.become_tandem.title"),
      id: "user_become_local",
      href: "/become-local",
      features: [
        t("index.features.become_tandem.features.1"),
        t("index.features.become_tandem.features.2"),
        t("index.features.become_tandem.features.3"),
      ],
      cta_text: t("become_tandem_partner"),
    },
  ];

  return (
    <section
      id="features"
      aria-label="Features"
      className="bg-slate-200 py-20 text-center text-slate-800 sm:py-28"
    >
      <SmallContainer>
        <p className="text-4xl font-bold tracking-tight sm:text-5xl">
          {t("index.features.title")}
        </p>
        <p className="mx-auto mt-6 max-w-2xl text-lg leading-8">
          {t("index.features.description")}
        </p>
        <div className="mx-auto mt-6 grid max-w-md grid-cols-1 gap-8 lg:mt-10 lg:max-w-4xl lg:grid-cols-2">
          {user_flows.map((tier) => (
            <div
              key={tier.id}
              className="flex flex-col justify-between rounded-lg bg-white p-8 shadow-xl ring-1 ring-gray-900/10 sm:p-10"
            >
              <div>
                <h3
                  id={tier.id}
                  className="text-3xl font-bold tracking-tight text-slate-800"
                >
                  {tier.title}
                </h3>
                <p className="mt-6 text-base leading-7 text-slate-700">
                  {tier.description}
                </p>
                <ul
                  role="list"
                  className="mt-10 space-y-4 text-left text-sm leading-6 text-slate-700"
                >
                  {tier.features.map((feature) => (
                    <li key={feature} className="flex gap-x-3">
                      <CheckCircleIcon
                        className="h-6 w-5 flex-none text-slate-700"
                        aria-hidden="true"
                      />
                      {feature}
                    </li>
                  ))}
                </ul>
              </div>
              <StaticI18nLink
                href={tier.href}
                aria-describedby={tier.id}
                className="mt-12 block rounded-md bg-slate-700 px-3.5 py-2.5 text-center text-sm font-semibold leading-6 text-white shadow-sm hover:bg-slate-700/80"
              >
                {tier.cta_text}
              </StaticI18nLink>
            </div>
          ))}
        </div>
      </SmallContainer>
    </section>
  );
};
