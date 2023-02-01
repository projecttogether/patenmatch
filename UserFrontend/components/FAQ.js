import { Disclosure, Transition } from "@headlessui/react";

import { DownArrowIcon } from "@/ui/icon";

export const Faq = ({ faq_list }) => {
  return (
    <div>
      {Object.entries(faq_list).map(([question, answer_parts], index) => {
        return (
          <Disclosure key={index} as="div" className="mt-2 first:mt-0">
            {({ open }) => (
              <>
                <Disclosure.Button className="flex w-full justify-between rounded-lg bg-slate-100 p-4 text-left  font-medium text-slate-900 space-x-2">
                  <span>{question}</span>
                  <DownArrowIcon
                    strokeWidth="2.5"
                    className={`${
                      open ? "rotate-180 transform" : "rotate-0"
                    } h-4 w-4 text-slate-700 shrink-0 mt-1`}
                  />
                </Disclosure.Button>
                <Transition
                  show={open}
                  enter="transition duration-30 ease-out"
                  enterFrom="transform scale-100 opacity-0"
                  enterTo="transform scale-100 opacity-100"
                  leave="transition duration-30 ease-out"
                  leaveFrom="transform scale-100 opacity-100"
                  leaveTo="transform scale-100 opacity-0"
                >
                  <Disclosure.Panel
                    className="px-4 pt-4 pb-2 text-base text-slate-700"
                    static
                  >
                    {answer_parts.map((answer_part, index) => (
                      <p className="mb-2" key={index}>
                        {answer_part}
                      </p>
                    ))}
                  </Disclosure.Panel>
                </Transition>
              </>
            )}
          </Disclosure>
        );
      })}
    </div>
  );
};
