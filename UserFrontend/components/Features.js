import { SmallContainer } from "@/components/Container";
import { CheckCircleIcon } from "@/ui/icon";
import { StaticI18nLink } from "@/components/StaticI18nLink";

export const Features = () => {
  const tiers = [
    {
      name: "Du bist Neuankömmling",
      id: "tier-hobby",
      href: "/find-local",
      features: [
        "Unterstützung bei dem Start in Deutschland",
        "Betreuung und Austausch zu unterschiedlichen Themen (z.B. Sport, Kultur, Freizeit, Behördenbegleitung, etc.)",
        "Förderung der Sprachkenntnisse",
        "Neue Kontakte und Freundschaften",
      ],
      cta_text: "Pat:in finden",
    },
    {
      name: "Du möchtest dich engagieren",
      id: "tier-team",
      href: "/become-local",
      features: [
        "Kultureller Austausch und Erweiterung des eigenen Horizonts",
        "Eigenbeitrag für mehr Teilhabe in deiner Stadt",
        "Neue Bekanntschaften und Freundschaften",
      ],
      cta_text: "Pat:in werden",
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
          Wobei können wir dir helfen?
        </p>
        <p className="mx-auto mt-6 max-w-2xl text-lg leading-8">
          Du suchst Unterstützung bei der Orientierung in Deutschland? Oder
          möchtest du dich als freiwilliger Helfer engagieren? Patenmatch bringt
          dich mit der passenden Patenschaftsorganisation zusammen.
        </p>
        <div className="mx-auto mt-6 grid max-w-md grid-cols-1 gap-8 lg:mt-10 lg:max-w-4xl lg:grid-cols-2">
          {tiers.map((tier) => (
            <div
              key={tier.id}
              className="flex flex-col justify-between rounded-lg bg-white p-8 shadow-xl ring-1 ring-gray-900/10 sm:p-10"
            >
              <div>
                <h3
                  id={tier.id}
                  className="text-3xl font-bold leading-7 tracking-tight text-slate-800"
                >
                  {tier.name}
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
