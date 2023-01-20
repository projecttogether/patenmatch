import LanguageMenu from "./LanguageMenu"
import { Disclosure } from "@headlessui/react"
import { MenuLink } from "./StaticI18nLink"
import { useTranslation } from "next-i18next"

import { useRouter } from "next/router"

const isCurrentPath = (routerPath, menuItemPath) => {
  return (
    routerPath.endsWith(menuItemPath) ||
    (routerPath === "/[locale]" && menuItemPath === "/")
  )
}

const PatenmatchLogo = () => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    width="35"
    height="35"
    viewBox="0 0 512 512"
    fill="none"
  >
    <path
      fillRule="evenodd"
      clipRule="evenodd"
      d="M273.459 67.4342C273.459 104.677 303.65 134.868 340.893 134.868C378.136 134.868 408.327 104.677 408.327 67.4342C408.327 30.1913 378.136 0 340.893 0C303.65 0 273.459 30.1913 273.459 67.4342ZM394.591 166.086C416.301 166.086 438.486 179.333 454.043 194.016C469.535 208.639 484.503 230.416 484.504 253.501C484.504 261.756 481.686 269.155 478.507 275.038C475.262 281.045 470.966 286.71 466.439 291.846C457.397 302.102 445.824 312.039 434.94 320.485C423.935 329.027 413.015 336.52 404.897 341.851C404.721 341.967 404.547 342.081 404.374 342.194L404.067 342.395C403.819 342.557 403.574 342.717 403.332 342.875V379.629V379.629V512H363.371V379.629H318.415V512H278.454V379.629H278.454V206.048L233.498 206.048V379.629V379.629V512H193.537V379.629H148.581V512H108.62L108.62 379.629V208.799C97.9966 211.852 89.4858 217.455 84.186 225.645C67.1604 251.955 67.2426 280.274 67.3839 329.014L67.384 329.033V329.038V329.044V329.05V329.056C67.3973 333.654 67.4112 338.434 67.4112 343.412H27.4503C27.4503 338.006 27.4134 332.664 27.3769 327.385C27.0617 281.753 26.7788 240.804 50.6365 203.935C69.6212 174.597 102.85 166.087 129.85 166.087C153.576 166.087 354.632 166.087 394.591 166.086ZM403.332 207.911C410.096 210.397 418.476 215.396 426.613 223.076C438.764 234.545 444.411 246.343 444.541 253.262C444.49 253.469 444.259 254.36 443.35 256.042C442.02 258.504 439.779 261.658 436.463 265.42C429.817 272.959 420.473 281.129 410.439 288.917C408.064 290.761 405.683 292.557 403.332 294.291V207.911ZM166.064 134.868C128.821 134.868 98.63 104.677 98.63 67.4342C98.63 30.1913 128.821 0 166.064 0C203.307 0 233.498 30.1913 233.498 67.4342C233.498 104.677 203.307 134.868 166.064 134.868Z"
      fill="#64748b"
    ></path>
  </svg>
)

export default function Navbar() {
  const { t } = useTranslation("common")
  const navigation = [
    { name: t("menu.home"), href: "/", current: true },
    {
      name: t("footer.register_organization"),
      href: "/organizations",
      current: false,
    },
    { name: "Locals", href: "/locals", current: false },
  ]

  const router = useRouter()

  return (
    <Disclosure as="nav" className="bg-slate-200 drop-shadow-md">
      {({ open }) => (
        <>
          <div className="mx-auto max-w-7xl px-2 sm:px-6 lg:px-8">
            <div className="relative flex h-16 items-center justify-between rtl:flex-row-reverse">
              <div className="absolute inset-y-0 left-0 flex items-center sm:hidden">
                {/* Mobile menu button*/}
                <Disclosure.Button className="inline-flex items-center justify-center rounded-md bg-slate-500 p-2 text-white hover:bg-slate-700 hover:text-white focus:outline-none focus:ring-2 focus:ring-inset focus:ring-white">
                  <span className="sr-only">Open main menu</span>
                  {open ? (
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      fill="none"
                      viewBox="0 0 24 24"
                      strokeWidth="1.5"
                      stroke="currentColor"
                      className="h-6 w-6"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M6 18L18 6M6 6l12 12"
                      />
                    </svg>
                  ) : (
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      fill="none"
                      viewBox="0 0 24 24"
                      strokeWidth="1.5"
                      stroke="currentColor"
                      className="h-6 w-6"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M3.75 6.75h16.5M3.75 12h16.5m-16.5 5.25h16.5"
                      />
                    </svg>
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
                        } rounded-md px-3 py-2 text-sm  hover:bg-slate-300`}
                        aria-current={item.current ? "page" : undefined}
                      >
                        {item.name}
                      </MenuLink>
                    ))}
                  </div>
                </div>
              </div>
              <div className="absolute inset-y-0 right-0 z-10 flex items-center pr-2 sm:static sm:inset-auto sm:ml-6 sm:pr-0">
                <LanguageMenu></LanguageMenu>
              </div>
            </div>
          </div>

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
                  aria-current={item.current ? "page" : undefined}
                >
                  {item.name}
                </MenuLink>
              ))}
            </div>
          </Disclosure.Panel>
        </>
      )}
    </Disclosure>
  )
}
