import { Fragment } from "react";

import { Menu, Transition } from "@headlessui/react";

import { MenuLink } from "@/components/StaticI18nLink";
import i18nConfig from "@/next-i18next.config";
import { LangIcon } from "@/ui/icon";

export const LanguageMenu = () => {
  return (
    <Menu as="div" className="relative inline-block text-left">
      <Menu.Button
        className="inline-flex w-full justify-center rounded-md bg-slate-500 p-2 text-sm font-medium text-white hover:bg-slate-700 "
        aria-label="Language Menu"
      >
        <LangIcon className="h-5 w-5" />
      </Menu.Button>
      <Transition
        as={Fragment}
        enter="transition ease-out duration-100"
        enterFrom="transform opacity-0 scale-95"
        enterTo="transform opacity-100 scale-100"
        leave="transition ease-in duration-75"
        leaveFrom="transform opacity-100 scale-100"
        leaveTo="transform opacity-0 scale-95"
      >
        <Menu.Items className="absolute right-0 z-20 mt-2 w-56 origin-top-right space-y-1 divide-y divide-gray-100 rounded-md bg-white p-1 shadow-lg ring-1 ring-gray-500/10">
          {i18nConfig.i18n.locales.map((lang, index) => {
            return (
              <Menu.Item key={index}>
                {({ active }) => (
                  <MenuLink
                    href=""
                    locale={lang}
                    className={`${
                      active ? "bg-slate-500 text-white" : "bg-white text-black"
                    } group flex w-full items-center rounded-md px-2 py-2 `}
                  >
                    {i18nConfig.i18n.localeLabels[index]}
                  </MenuLink>
                )}
              </Menu.Item>
            );
          })}
        </Menu.Items>
      </Transition>
    </Menu>
  );
};
