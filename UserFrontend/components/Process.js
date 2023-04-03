import { SmallContainer } from "@/components/Container";
import clsx from "clsx";
import { Tab } from "@headlessui/react";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { useTranslation } from "next-i18next";

export const Process = () => {
  const { t } = useTranslation("common");
  const categories = [
    {
      title: t("index.process.find_tandem.title"),
      heading: t("index.process.find_tandem.heading"),
      text: t("index.process.find_tandem.text"),
      cta_text: t("index.process.find_tandem.cta_text"),
      cta_href: "/find-local",
      steps: [
        {
          id: "1",
          name: t("index.process.find_tandem.steps.1.name"),
          description: t("index.process.find_tandem.steps.1.description"),
        },
        {
          id: "2",
          name: t("index.process.find_tandem.steps.2.name"),
          description: t("index.process.find_tandem.steps.2.description"),
        },
        {
          id: "3",
          name: t("index.process.find_tandem.steps.3.name"),
          description: t("index.process.find_tandem.steps.3.description"),
        },
        {
          id: "4",
          name: t("index.process.find_tandem.steps.4.name"),
          description: t("index.process.find_tandem.steps.4.description"),
        },
      ],
    },
    {
      title: t("index.process.become_tandem.title"),
      heading: t("index.process.become_tandem.heading"),
      text: t("index.process.become_tandem.text"),
      cta_text: t("index.process.become_tandem.cta_text"),
      cta_href: "/become-local",
      steps: [
        {
          id: "1",
          name: t("index.process.become_tandem.steps.1.name"),
          description: t("index.process.become_tandem.steps.1.description"),
        },
        {
          id: "2",
          name: t("index.process.become_tandem.steps.2.name"),
          description: t("index.process.become_tandem.steps.2.description"),
        },
        {
          id: "3",
          name: t("index.process.become_tandem.steps.3.name"),
          description: t("index.process.become_tandem.steps.3.description"),
        },
      ],
    },
    {
      title: t("index.process.organization.title"),
      heading: t("index.process.organization.heading"),
      text: t("index.process.organization.text"),
      cta_text: t("index.process.organization.cta_text"),
      cta_href: "/register-organization",
      steps: [
        {
          id: "1",
          name: t("index.process.organization.steps.1.name"),
          description: t("index.process.organization.steps.1.description"),
        },
        {
          id: "2",
          name: t("index.process.organization.steps.2.name"),
          description: t("index.process.organization.steps.2.description"),
        },
        {
          id: "3",
          name: t("index.process.organization.steps.3.name"),
          description: t("index.process.organization.steps.3.description"),
        },
      ],
    },
  ];
  return (
    <section
      id="process"
      aria-label="Process"
      className="bg-slate-800 py-20 sm:py-28"
    >
      <SmallContainer className="">
        <Tab.Group>
          <Tab.List className="flex space-x-5 overflow-scroll border-b border-white/20 pb-4 sm:-ml-4 sm:overflow-auto">
            {Object.values(categories).map((category) => (
              <Tab
                key={category.title}
                className={({ selected }) =>
                  clsx(
                    'sm:text-md leading-5" rounded-md py-2 px-4 text-sm font-medium',
                    selected
                      ? "bg-white/10 text-white shadow"
                      : "text-slate-100 hover:bg-white/20 hover:text-slate-200",
                  )
                }
              >
                {category.title}
              </Tab>
            ))}
          </Tab.List>
          <Tab.Panels className="pt-6">
            {Object.values(categories).map((category, idx) => (
              <Tab.Panel key={idx}>
                <div className="grid grid-cols-1 justify-between gap-8 lg:grid-cols-2">
                  <div className="text-white">
                    <h1 className="mt-4 text-4xl font-bold sm:text-5xl lg:mt-12">
                      {category.heading}
                    </h1>
                    <p className="mt-6 text-lg leading-8">{category.text}</p>
                    <StaticI18nLink
                      href={category.cta_href}
                      className="text-md mt-8 inline-flex rounded-md bg-white/10 px-3.5 py-2.5 text-sm font-semibold leading-6 text-white shadow-sm hover:bg-white/20 lg:mt-16"
                    >
                      {category.cta_text}
                    </StaticI18nLink>
                  </div>
                  <Steps className="mt-6 sm:mt-0" steps={category.steps} />
                </div>
              </Tab.Panel>
            ))}
          </Tab.Panels>
        </Tab.Group>
      </SmallContainer>
    </section>
  );
};

const Steps = ({ className, steps }) => {
  return (
    <ol role="list" className={className}>
      {steps.map((step, stepIdx) => (
        <li
          key={step.name}
          className={clsx(
            stepIdx !== steps.length - 1 && "pb-8",
            "relative mx-auto flex max-w-sm flex-col items-center",
          )}
        >
          {
            <>
              {stepIdx !== steps.length - 1 ? (
                <div
                  className="border-left absolute top-4 left-1/2 mt-0.5 h-full w-0.5 border-l-2 border-dotted border-white/70"
                  aria-hidden="true"
                />
              ) : null}
              <span className="relative z-10 w-full rounded-lg bg-slate-200 py-6 px-6 shadow-xl ring-1 ring-gray-900/10 sm:w-96">
                <h4 className="text-sm font-medium text-gray-900">
                  {step.name}
                </h4>
                <p className="text-sm text-gray-700">{step.description}</p>
              </span>
            </>
          }
        </li>
      ))}
    </ol>
  );
};
