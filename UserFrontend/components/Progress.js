import { CheckIcon } from "@/ui/icon";

export const Progress = ({ className }) => {
  const steps = [
    {
      name: "Formular ausfüllen",
      description: "Fülle das Formular auf der Seite aus.",
      href: "#",
      status: "complete",
    },
    {
      name: "Anfrage abschicken",
      description:
        "Wir leiten Deine Anfrage an ein passendes Patenschaftsprogramm weiter.",
      href: "#",
      status: "current",
    },
    {
      name: "Anmeldungsbestätigung",
      description:
        "Nach Deiner Anmeldung bekommst Du eine E-Mail für die Bestätigung Deiner Anfrage. Prüf gern Dein Spam-Ordner, sollte die E-Mail nicht ankommen.",
      href: "#",
      status: "upcoming",
    },
    {
      name: "Matching",
      description:
        "Nachdem Du die E-Mail bestätigt hast, suchen wir für Dich die perfekte Organisation in Deiner Stadt. Beachte, dass wir Dich nicht ohne Deine Bestätigung mit der Organisation verbinden.",
      href: "#",
      status: "upcoming",
    },
    {
      name: "Rückmeldung",
      description:
        "Die Patenschaftsorganisation meldet sich bei Dir zurück, sobald sie einen Paten oder eine Patin für Dich haben.",
      href: "#",
      status: "upcoming",
    },
  ];
  return (
    <ol role="list" className={className}>
      {steps.map((step, stepIdx) => (
        <li
          key={step.name}
          className={`
            ${stepIdx !== steps.length - 1 ? "pb-10" : ""} relative
            `}
        >
          {step.status === "complete" ? (
            <>
              {stepIdx !== steps.length - 1 ? (
                <div
                  className="absolute top-4 left-4 -ml-px mt-0.5 h-full w-0.5 bg-slate-600"
                  aria-hidden="true"
                />
              ) : null}
              <a href={step.href} className="group relative flex items-start">
                <span className="flex h-9 items-center">
                  <span className="relative z-10 flex h-8 w-8 items-center justify-center rounded-full bg-slate-600 group-hover:bg-slate-800">
                    <CheckIcon
                      className="h-5 w-5 text-white"
                      aria-hidden="true"
                    />
                  </span>
                </span>
                <span className="ml-4 flex min-w-0 flex-col">
                  <span className="text-sm font-medium">{step.name}</span>
                  <span className="text-sm text-gray-500">
                    {step.description}
                  </span>
                </span>
              </a>
            </>
          ) : step.status === "current" ? (
            <>
              {stepIdx !== steps.length - 1 ? (
                <div
                  className="absolute top-4 left-4 -ml-px mt-0.5 h-full w-0.5 bg-gray-300"
                  aria-hidden="true"
                />
              ) : null}
              <a
                href={step.href}
                className="group relative flex items-start"
                aria-current="step"
              >
                <span className="flex h-9 items-center" aria-hidden="true">
                  <span className="relative z-10 flex h-8 w-8 items-center justify-center rounded-full border-2 border-slate-600 bg-white">
                    <span className="h-2.5 w-2.5 rounded-full bg-slate-600" />
                  </span>
                </span>
                <span className="ml-4 flex min-w-0 flex-col">
                  <span className="text-sm font-medium text-slate-600">
                    {step.name}
                  </span>
                  <span className="text-sm text-gray-500">
                    {step.description}
                  </span>
                </span>
              </a>
            </>
          ) : (
            <>
              {stepIdx !== steps.length - 1 ? (
                <div
                  className="absolute top-4 left-4 -ml-px mt-0.5 h-full w-0.5 bg-gray-300"
                  aria-hidden="true"
                />
              ) : null}
              <a href={step.href} className="group relative flex items-start">
                <span className="flex h-9 items-center" aria-hidden="true">
                  <span className="relative z-10 flex h-8 w-8 items-center justify-center rounded-full border-2 border-gray-300 bg-white group-hover:border-gray-400">
                    <span className="h-2.5 w-2.5 rounded-full bg-transparent group-hover:bg-gray-300" />
                  </span>
                </span>
                <span className="ml-4 flex min-w-0 flex-col">
                  <span className="text-sm font-medium text-gray-500">
                    {step.name}
                  </span>
                  <span className="text-sm text-gray-500">
                    {step.description}
                  </span>
                </span>
              </a>
            </>
          )}
        </li>
      ))}
    </ol>
  );
};
