import { SmallContainer } from "@/components/Container";
import { CheckIcon } from "@/ui/icon";
export const Features = () => {
  const tiers = [
    {
      name: "Pat:in finden",
      id: "tier-hobby",
      href: "#",
      features: [
        "Unterstützung bei dem Start in Deutschland",
        "Betreuung und Austausch zu unterschiedlichen Themen (z.B. Sport, Kultur, Freizeit, Behördenbegleitung, etc.)",
        "Förderung der Sprachkenntnisse",
        "Neue Kontakte und Freundschaften",
      ],
    },
    {
      name: "Pat:in werden",
      id: "tier-team",
      href: "#",
      features: [
        "Kultureller Austausch und Erweiterung des eigenen Horizonts",
        "Eigenbeitrag für mehr Teilhabe in deiner Stadt",
        "Neue Bekanntschaften und Freundschaften",
      ],
    },
  ];

  return (
    <section
      id="features"
      aria-label="Features"
      className="py-10 text-center text-slate-800 sm:py-16"
    >
      <SmallContainer>
        <p className="text-4xl font-bold tracking-tight sm:text-5xl">
          The right price for you, <br className="hidden sm:inline lg:hidden" />
          whoever you are
        </p>
        <p className="mx-auto mt-6 max-w-2xl text-lg leading-8">
          Lorem ipsum dolor sit, amet consectetur adipisicing elit. Velit
          numquam eligendi quos odit doloribus molestiae voluptatum.
        </p>
        <div className="mx-auto mt-6 grid max-w-md grid-cols-1 gap-8 lg:max-w-4xl lg:grid-cols-2">
          {tiers.map((tier) => (
            <div
              key={tier.id}
              className="flex flex-col justify-between rounded-3xl bg-white p-8 shadow-xl ring-1 ring-gray-900/10 sm:p-10"
            >
              <div>
                <h3
                  id={tier.id}
                  className="text-3xl font-bold leading-7 tracking-tight text-slate-600"
                >
                  {tier.name}
                </h3>
                <p className="mt-6 text-base leading-7 text-gray-600">
                  {tier.description}
                </p>
                <ul
                  role="list"
                  className="mt-10 space-y-4 text-left text-sm leading-6 text-gray-600"
                >
                  {tier.features.map((feature) => (
                    <li key={feature} className="flex gap-x-3">
                      <CheckIcon
                        className="h-6 w-5 flex-none text-slate-600"
                        aria-hidden="true"
                      />
                      {feature}
                    </li>
                  ))}
                </ul>
              </div>
              <a
                href={tier.href}
                aria-describedby={tier.id}
                className="mt-8 block rounded-md bg-slate-600 px-3.5 py-2 text-center text-sm font-semibold leading-6 text-white shadow-sm hover:bg-slate-500 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-600"
              >
                Get started today
              </a>
            </div>
          ))}
        </div>
      </SmallContainer>
    </section>
  );
};
