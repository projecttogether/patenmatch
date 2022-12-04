import { Menu, Transition } from "@headlessui/react"
import { Fragment } from "react"

import { MenuLink } from "./StaticI18nLink"
import i18nConfig from "../next-i18next.config"

const LangIcon = () => {
  return (
    <svg
      xmlns="http://www.w3.org/2000/svg"
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth="1.5"
      stroke="currentColor"
      className="h-5 w-5"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M10.5 21l5.25-11.25L21 21m-9-3h7.5M3 5.621a48.474 48.474 0 016-.371m0 0c1.12 0 2.233.038 3.334.114M9 5.25V3m3.334 2.364C11.176 10.658 7.69 15.08 3 17.502m9.334-12.138c.896.061 1.785.147 2.666.257m-4.589 8.495a18.023 18.023 0 01-3.827-5.802"
      />
    </svg>
  )
}

const LanguageMenu = () => {
  return (
    <Menu as="div" className="relative inline-block text-left">
      <Menu.Button
        className="inline-flex w-full justify-center rounded-md bg-slate-500 p-2 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus-visible:ring-2 focus-visible:ring-white focus-visible:ring-opacity-75"
        aria-label="Language Menu"
      >
        <LangIcon />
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
        <Menu.Items className="absolute right-0 mt-2 w-56 origin-top-right divide-y divide-gray-100 rounded-md bg-white p-1 shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none">
          {i18nConfig.i18n.locales.map((lang, index) => {
            return (
              <Menu.Item key={index}>
                {({ active }) => (
                  <MenuLink
                    href=""
                    locale={lang}
                    className={`${
                      active ? "bg-slate-500 text-white" : "bg-white text-black"
                    } group flex w-full items-center rounded-md px-2 py-2 text-sm`}
                  >
                    {i18nConfig.i18n.localeLabels[index]}
                  </MenuLink>
                )}
              </Menu.Item>
            )
          })}
        </Menu.Items>
      </Transition>
    </Menu>
  )
}

export default LanguageMenu
