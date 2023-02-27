import { CheckIcon } from "@/ui/icon";

export const Steps = ({ className }) => {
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
    {
      id: "5",
      name: "Preview",
      description: "Iusto et officia maiores porro ad non quas.",
      href: "#",
      status: "upcoming",
    },
  ];
  return (
    <nav aria-label="Progress" className={className}>
      <ol role="list">
        {steps.map((step, stepIdx) => (
          <li
            key={step.name}
            className={`${stepIdx !== steps.length - 1 ? "pb-8" : ""} relative`}
          >
            {
              <>
                {stepIdx !== steps.length - 1 ? (
                  <div
                    className="absolute top-4 left-48 mt-0.5 h-full w-0.5 bg-none border-left border-dotted border-l-2 border-slate-800/50"
                    aria-hidden="true"
                  />
                ) : null}
                <a
                  href={step.href}
                  className="group relative flex items-start"
                  aria-current="step"
                >
                  <span className="flex items-center" aria-hidden="true">
                    <span className="relative z-10 flex py-6 w-96 px-4 items-center shadow-xl ring-1 ring-gray-900/10 rounded-lg bg-slate-800">
                      <div
                        className={`${
                          parseInt(stepIdx) % 2 == 0
                            ? "-left-2 -top-2"
                            : "-right-2 -top-2"
                        } absolute rounded-lg px-2 py-0.5 font-[800] shadow-xl ring-1 ring-slate-800/10 text-3xl text-slate-800 bg-slate-200`}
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
    </nav>
  );
};
