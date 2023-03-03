import { SmallContainer } from "@/components/Container";
import clsx from "clsx";
import { Tab } from "@headlessui/react";

export const Process = () => {
  const categories = {
    Newcomer: {
      heading: "Heading Newcomer",
      text: "Amet ea mollit amet Lorem duis cupidatat id exercitation. Laborum laborum velit et aliquip do consectetur sint et anim ipsum qui. Ex excepteur irure esse exercitation ex incididunt nulla labore dolore labore aliquip est elit fugiat. Magna eiusmod exercitation laboris nostrud reprehenderit sunt excepteur ex laborum enim pariatur amet cupidatat. Lorem irure dolore mollit eu.",
      cta_text: "CTA Newcomer",
      steps: [
        {
          id: "1",
          name: "Fülle das Kontaktformular aus",
          description: "Gib an, wo du nach einer Organisation suchst.",
          href: "#",
          status: "complete",
        },
        {
          id: "2",
          name: "Bestätige deine E-Mail-Adresse",
          description:
            "Wir schicken dir eine E-Mail. Bestätige die E-Mail Adresse, um fortzufahren.",
          href: "#",
          status: "current",
        },
        {
          id: "3",
          name: "Wir finden die passende Organisation für dich",
          description:
            "Aus unserer Datenbank verschiedenster Organisationen in ganz Deutschland suchen wir die passende für dich.",
          href: "#",
          status: "upcoming",
        },
        {
          id: "4",
          name: "Kontaktaufnahme von der Organisation",
          description:
            "Die für dich passende Organisation wird sich schnellstmöglich per E-Mail bei dir melden.",
          href: "#",
          status: "upcoming",
        },
      ],
    },
    Local: {
      heading: "Heading Local",
      text: "Text Local",
      cta_text: "CTA Local",
      steps: [
        {
          id: "1",
          name: "Suchen",
          description: "Vitae sed mi luctus laoreet.",
          href: "#",
          status: "complete",
        },
        {
          id: "2",
          name: "Finden",
          description: "Cursus semper viverra facilisis et et some more.",
          href: "#",
          status: "current",
        },
        {
          id: "3",
          name: "???",
          description: "Penatibus eu quis ante.",
          href: "#",
          status: "upcoming",
        },
        {
          id: "4",
          name: "Profit 💸",
          description: "Faucibus nec enim leo et.",
          href: "#",
          status: "upcoming",
        },
      ],
    },
    Organization: {
      heading: "Heading Org",
      text: "Text Org",
      cta_text: "CTA Org",
      steps: [
        {
          id: "1",
          name: "Suchen",
          description: "Vitae sed mi luctus laoreet.",
          href: "#",
          status: "complete",
        },
        {
          id: "2",
          name: "Finden",
          description: "Cursus semper viverra facilisis et et some more.",
          href: "#",
          status: "current",
        },
        {
          id: "3",
          name: "???",
          description: "Penatibus eu quis ante.",
          href: "#",
          status: "upcoming",
        },
        {
          id: "4",
          name: "Profit 💸",
          description: "Faucibus nec enim leo et.",
          href: "#",
          status: "upcoming",
        },
      ],
    },
  };
  return (
    <section
      id="process"
      aria-label="Process"
      className="bg-slate-800 py-20 sm:py-28"
    >
      <SmallContainer className="">
        <Tab.Group>
          <Tab.List className="-ml-4 flex space-x-5 border-b border-white/20 pb-4">
            {Object.keys(categories).map((category) => (
              <Tab
                key={category}
                className={({ selected }) =>
                  clsx(
                    'text-md leading-5" rounded-md py-2 px-4 font-medium',
                    selected
                      ? "bg-white/20 text-white shadow"
                      : "text-slate-100 hover:bg-white/20 hover:text-slate-200",
                  )
                }
              >
                {category}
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
                    <a
                      href=""
                      className="text-md mt-8 inline-block rounded-md bg-slate-200 px-3.5 py-2 text-center font-semibold leading-6 text-slate-800 shadow-sm hover:bg-slate-500 lg:mt-16"
                    >
                      {category.cta_text}
                    </a>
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
              <span className="relative z-10 w-full rounded-lg bg-slate-300 py-6 px-6 shadow-xl ring-1 ring-gray-900/10 sm:w-96">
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
