import { Disclosure, Transition } from "@headlessui/react";
import { useTranslation } from "next-i18next";
import { SmallContainer } from "@/components/Container";
import clsx from "clsx";
import backgroundImage from "@/public/background2.webp";
import Image from "next/image";

import { DownArrowIcon } from "@/ui/icon";

export const FAQ = () => {
  const { t } = useTranslation("common");

  const faq_list = {
    [t("faq_1.question")]: [
      t("faq_1.answer_1"),
      t("faq_1.answer_2"),
      t("faq_1.answer_3"),
      t("faq_1.answer_4"),
    ],
    [t("faq_2.question")]: [
      t("faq_2.answer_1"),
      t("faq_2.answer_2"),
      t("faq_2.answer_3"),
    ],
    [t("faq_3.question")]: [t("faq_3.answer_1"), t("faq_3.answer_2")],
    [t("faq_4.question")]: [t("faq_4.answer_1"), t("faq_4.answer_2")],
  };

  return (
    <section
      id="faq"
      aria-label="FAQ"
      className="relative overflow-hidden bg-slate-800 py-20 sm:py-28"
    >
      <SmallContainer className="relative max-w-md divide-y divide-white/20 lg:max-w-4xl">
        <h2 className="pb-4 text-3xl font-bold leading-10 tracking-tight text-white sm:text-4xl">
          Frequently asked questions
        </h2>
        <div className="mt-6 divide-y divide-white/20">
          {Object.entries(faq_list).map(([question, answer_parts], index) => {
            return (
              <Disclosure key={index} as="div" className="py-6">
                {({ open }) => (
                  <>
                    <Disclosure.Button className="flex w-full justify-between text-left font-semibold text-white">
                      <span>{question}</span>
                      <DownArrowIcon
                        strokeWidth="2.5"
                        className={clsx(
                          open ? "rotate-180 transform" : "rotate-0",
                          "mt-1 h-4 w-4 shrink-0 text-white",
                        )}
                      />
                    </Disclosure.Button>
                    <Transition
                      show={open}
                      enter="transition duration-30 ease-in-out"
                      enterFrom="transform scale-100 opacity-0"
                      enterTo="transform scale-100 opacity-100"
                      leave="transition duration-30 ease-in-out"
                      leaveFrom="transform scale-100 opacity-100"
                      leaveTo="transform scale-100 opacity-0"
                    >
                      <Disclosure.Panel
                        className="pt-4 pb-2 text-base text-slate-700"
                        static
                      >
                        {answer_parts.map((answer_part, index) => (
                          <p
                            className="text-base leading-7 text-gray-300"
                            key={index}
                          >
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
      </SmallContainer>
    </section>
  );
};
