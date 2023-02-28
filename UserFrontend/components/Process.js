import { SmallContainer } from "@/components/Container";
import clsx from "clsx";
export const Process = () => {
  return (
    <section id="process" aria-label="Process" className="py-10 sm:py-16">
      <SmallContainer className="grid grid-cols-1 items-center justify-between gap-8 lg:grid-cols-2">
        <div>
          <h1 className="text-4xl font-bold sm:mt-10 sm:text-5xl">
            Data to enrich your online business
          </h1>
          <p className="mt-6 text-lg leading-8">
            Ea non deserunt fugiat. Aliqua velit et in dolore et quis ex esse.
            In fugiat est laborum labore commodo proident esse minim nostrud
            labore. Minim labore excepteur velit sunt. Reprehenderit incididunt
            elit ullamco. Nisi proident in non adipisicing sint et amet ad
            consectetur. Mollit do laboris minim deserunt. Aliqua irure velit
            anim sint magna laborum reprehenderit sint esse dolor nulla eu duis
            ad. Ea non deserunt fugiat. Aliqua velit et in dolore et quis ex
            esse. In fugiat est laborum labore commodo proident esse minim
            nostrud labore. Minim labore excepteur velit sunt. Reprehenderit
            incididunt elit ullamco. Nisi proident in non adipisicing sint et
            amet ad consectetur. Mollit do laboris minim deserunt. Aliqua irure
            velit anim sint magna laborum reprehenderit sint esse dolor nulla eu
            duis ad.
          </p>
        </div>
        <Steps />
      </SmallContainer>
    </section>
  );
};

const Steps = ({ className }) => {
  const steps = [
    {
      id: "1",
      name: "Create account",
      description: "Vitae sed mi luctus laoreet.",
      href: "#",
      status: "complete",
    },
    {
      id: "2",
      name: "Profile information",
      description: "Cursus semper viverra facilisis et et some more.",
      href: "#",
      status: "current",
    },
    {
      id: "3",
      name: "Business information",
      description: "Penatibus eu quis ante.",
      href: "#",
      status: "upcoming",
    },
    {
      id: "4",
      name: "Theme",
      description: "Faucibus nec enim leo et.",
      href: "#",
      status: "upcoming",
    },
  ];
  return (
    <ol role="list" className={className}>
      {steps.map((step, stepIdx) => (
        <li
          key={step.name}
          className={clsx(stepIdx !== steps.length - 1 && "pb-8", "relative")}
        >
          {
            <>
              {stepIdx !== steps.length - 1 ? (
                <div
                  className="border-left absolute top-4 left-48 mt-0.5 h-full w-0.5 border-l-2 border-dotted border-slate-800/50 bg-none"
                  aria-hidden="true"
                />
              ) : null}
              <a
                href={step.href}
                className="group relative flex items-start"
                aria-current="step"
              >
                <span className="flex items-center" aria-hidden="true">
                  <span className="relative z-10 flex w-96 items-center rounded-lg bg-slate-800 py-6 px-4 shadow-xl ring-1 ring-gray-900/10">
                    <div
                      className={`${
                        parseInt(stepIdx) % 2 == 0
                          ? "-left-2 -top-2"
                          : "-right-2 -top-2"
                      } absolute rounded-lg bg-slate-200 px-2 py-0.5 text-3xl font-[800] text-slate-800 shadow-xl ring-1 ring-slate-800/10`}
                    >
                      {step.id}
                    </div>
                    <span className="ml-8 flex min-w-0 flex-col">
                      <span className="text-sm font-medium text-slate-200">
                        {step.name}
                      </span>
                      <span className="text-sm text-slate-300">
                        {step.description}
                      </span>
                    </span>
                  </span>
                </span>
              </a>
            </>
          }
        </li>
      ))}
    </ol>
  );
};
