import i18nextConfig from "../../next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "../../getI18nPaths"

import Container from "../../components/Container"
import Section from "../../components/Section"

const About = () => {
  const { t, i18n } = useTranslation("common")

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container t={t}>
        <div className="mx-auto flex max-w-4xl flex-col items-start justify-center border-gray-200  dark:border-gray-700">
          <Section>
            <h4 className="text-lg font-medium">
              This could be an about page!
            </h4>
            <p>Hello second page!</p>
          </Section>
        </div>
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
      ["about", "footer"],
      i18nextConfig,
    )),
  },
})

export default About
