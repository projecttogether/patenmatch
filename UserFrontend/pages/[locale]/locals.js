import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"

import Container from "../../components/Container"
import Section from "../../components/Section"
import { useState } from "react"

const localsData = [
  {
    id: 0,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
  },
  {
    id: 1,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
  },
  {
    id: 2,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
  },
  {
    id: 3,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
  },
  {
    id: 4,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
  },
  {
    id: 5,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
  },
]

const About = () => {
  const { t, i18n } = useTranslation("common")

  const [selected, setSelected] = useState(undefined)

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6  lg:max-w-7xl lg:px-8">
          <Section>
            <div className="flex justify-between">
              <label
                htmlFor="zipcode"
                className="block text-sm font-medium text-gray-700"
              >
                Zipcode
              </label>
            </div>
            <div className="mt-1 flex space-x-2">
              <input
                type="text"
                minLength={5}
                maxLength={5}
                name="zipcode"
                id="zipcode"
                className="grow rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
                placeholder="10567"
                aria-describedby="zipcode"
              />
              <button
                type="submit"
                className="inline-flex w-full justify-center rounded-md bg-slate-600 py-2 px-12 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 md:w-6"
              >
                Search
              </button>
            </div>
          </Section>
        </div>
        <div className="h-4" />
        <div className="mx-auto max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-8 lg:px-8">
          <main className="space-y-2 lg:col-span-12 xl:col-span-6">
            {localsData.map((local) => {
              return (
                <button
                  key={local.id}
                  className="text-left"
                  onClick={() => setSelected(local)}
                >
                  <Section border={selected?.id === local.id}>
                    <h1 className="text-lg font-medium">{local.name}</h1>
                    <p>
                      {local.description.length >= 60
                        ? `${local.description.substring(0, 60)}...`
                        : local.description}
                    </p>
                  </Section>
                </button>
              )
            })}
          </main>
          <aside className="hidden lg:block xl:col-span-6">
            {selected ? (
              <div className="sticky top-6 space-y-4">
                <Section>
                  <div className="">
                    <img src={selected?.logo} alt="Logo" layout="responsive" />
                  </div>
                  <h1 className="text-lg font-medium">{selected?.name}</h1>
                  <p>{selected?.description}</p>
                </Section>
              </div>
            ) : (
              <></>
            )}
          </aside>
        </div>
        {/* <div className="mx-auto flex max-w-full flex-col items-start justify-center border-gray-200  dark:border-gray-700">
            <div className="h-4" />
            <Section>
              <h1 className="text-lg font-medium">Locals</h1>
              <p>Hello locals page!</p>
            </Section>
          </div> */}
      </Container>
    </main>
  )
}

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
})

export const getStaticProps = async (ctx) => ({
  props: {
    ...(await serverSideTranslations(
      ctx?.params?.locale,
      ["common"],
      i18nextConfig,
    )),
  },
})

export default About
