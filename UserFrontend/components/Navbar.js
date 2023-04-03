import { useRouter } from "next/router";

import { Disclosure } from "@headlessui/react";
import { useTranslation } from "next-i18next";

import { LanguageMenu } from "@/components/LanguageMenu";
import { MenuLink } from "@/components/StaticI18nLink";
import { BurgerMenuIcon, PatenmatchLogo, XIcon } from "@/ui/icon";
import { SmallContainer } from "@/components/Container";

const isCurrentPath = (routerPath, menuItemPath) => {
  return (
    routerPath.endsWith(menuItemPath) ||
    (routerPath === "/[locale]" && menuItemPath === "/")
  );
};

export const Navbar = () => {
  const { t } = useTranslation("common");
  const navigation = [
    { name: t("menu.find_local"), href: "/find-local", current: false },
    { name: t("menu.become_local"), href: "/become-local", current: false },
    {
      name: t("menu.register_organization"),
      href: "/register-organization",
      current: false,
    },
  ];

  const router = useRouter();

  return (
    <Disclosure
      as="nav"
      className="relative z-10 bg-white focus:bg-slate-200 focus:drop-shadow-md"
    >
      {({ open }) => (
        <>
          <SmallContainer>
            <div className="relative flex h-16 items-center justify-between rtl:flex-row-reverse">
              <div className="absolute inset-y-0 left-0 flex items-center sm:hidden">
                {/* Mobile menu button*/}
                <Disclosure.Button className="inline-flex items-center justify-center rounded-md bg-slate-500 p-2 text-white hover:bg-slate-700 hover:text-white focus:outline-none focus:ring-2 focus:ring-inset focus:ring-white">
                  <span className="sr-only">Open main menu</span>
                  {open ? (
                    <XIcon className="h-5 w-5" />
                  ) : (
                    <BurgerMenuIcon className="h-5 w-5" />
                  )}
                </Disclosure.Button>
              </div>
              <div className="flex flex-1 items-center justify-center rtl:flex-row-reverse sm:items-stretch sm:justify-start">
                <div className="flex flex-shrink-0 items-center">
                  <MenuLink href="/">
                    <PatenmatchLogo />
                    <span className="sr-only">Go to start page.</span>
                  </MenuLink>
                </div>
                <div className="hidden sm:ml-6 sm:block">
                  <div className="flex space-x-4 ltr:flex-row rtl:flex-row-reverse">
                    {navigation.map((item) => (
                      <MenuLink
                        key={item.name}
                        href={item.href}
                        className={`${
                          isCurrentPath(router.pathname, item.href)
                            ? "text-slate-900"
                            : "text-slate-600"
                        } rounded-md px-3 py-2 text-sm font-semibold hover:bg-slate-200`}
                        aria-current={
                          isCurrentPath(router.pathname, item.href)
                            ? "page"
                            : undefined
                        }
                      >
                        {item.name}
                      </MenuLink>
                    ))}
                  </div>
                </div>
              </div>
              <div className="absolute inset-y-0 right-0 z-10 flex items-center pr-2 sm:static sm:inset-auto sm:ml-6 sm:pr-0">
                <LanguageMenu />
              </div>
            </div>
          </SmallContainer>

          <Disclosure.Panel className="sm:hidden">
            <div className="space-y-1 px-2 pt-2 pb-3">
              {navigation.map((item) => (
                <MenuLink
                  key={item.name}
                  href={item.href}
                  className={`${
                    isCurrentPath(router.pathname, item.href)
                      ? "text-slate-900"
                      : "text-slate-500"
                  } block rounded-md px-3 py-2 text-base font-medium hover:bg-slate-300`}
                  aria-current={
                    isCurrentPath(router.pathname, item.href)
                      ? "page"
                      : undefined
                  }
                >
                  {item.name}
                </MenuLink>
              ))}
            </div>
          </Disclosure.Panel>
        </>
      )}
    </Disclosure>
  );
};
