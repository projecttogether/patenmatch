import { useState } from "react"
import useSWR from "swr"

import Container from "@/components/Container"
import Section from "@/components/Section"

import { getI18nPaths } from "@/getI18nPaths"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { useTranslation } from "next-i18next"
import i18nextConfig from "@/next-i18next.config"

import { OrganizationPageSearch } from "@/components/organization/OrganizationSearch"
import { OrganizationCard } from "@/components/organization/OrganizationCard"

const localsData = [
  {
    id: 0,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "'Balu und du' ist eine bundesweite Patenschaftsorganisation, die sich darauf konzentriert, Grundschulkinder im außerschulischen Bereich zu fördern. Durch persönliche Zugewandtheit und aktive Freizeitgestaltung unterstützen die Paten Kinder dabei, sich in unserer Gesellschaft zu entwickeln und zu lernen, wie man die Herausforderungen des Alltags erfolgreich meistern kann. Mit 'Balu und du' können Sie einen wichtigen Beitrag dazu leisten, Kinder auf ihrem Weg zu einer erfolgreichen Zukunft zu unterstützen. Werden Sie jetzt Pate und helfen Sie einem Kind dabei, sein volles Potenzial zu entfalten.",
    link: "https://www.balu-und-du.de/",
    postal_adress: 10179,
    target_groups: ["Child (up to 12 years)", "Adolescent", "Senior"],
  },
  {
    id: 1,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "'biffy Berlin' ist eine Patenschaftsorganisation, die Kinder und Jugendliche dabei unterstützt, sich zu selbstbewussten Persönlichkeiten zu entwickeln. Durch Vermittlung von freiwillig engagierten Erwachsenen, die Zeit und Zuwendung schenken, bauen Patenkind und Pate eine lebendige 1-zu-1 Beziehung auf. Unsere Koordinator*innen begleiten die Patenschaften und bieten Workshops, Gruppentreffen und individuelle Beratung an. Werden Sie jetzt Pate bei 'biffy Berlin' und unterstützen Sie Kinder und Jugendliche dabei, ihr volles Potenzial zu entfalten.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10179,
    target_groups: ["Senior", "Individual (Adult)"],
  },
  {
    id: 2,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Die 'Bundesarbeitsgemeinschaft Seniorenbüros' ist eine Patenschaftsorganisation, die sich auf die Förderung des bürgerschaftlichen Engagements älterer Menschen konzentriert. Durch Vermittlung von Engagement im lokalen Umfeld und die Organisation eigener Projekte, sowie Begleitung und Qualifizierung, schaffen sie angemessene Rahmenbedingungen für Senioren. Werden Sie jetzt Pate und unterstützen Sie ältere Menschen dabei, sich aktiv am gesellschaftlichen Leben zu beteiligen.",
    link: "https://seniorenbueros.org/",
    postal_adress: 12001,
    target_groups: [
      "Senior",
      "Adolescent",
      "Individual (Adult)",
      "Child (up to 12 years)",
    ],
  },
  {
    id: 3,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "'Balu und du' ist eine bundesweite Patenschaftsorganisation, die sich darauf konzentriert, Grundschulkinder im außerschulischen Bereich zu fördern. Durch persönliche Zugewandtheit und aktive Freizeitgestaltung unterstützen die Paten Kinder dabei, sich in unserer Gesellschaft zu entwickeln und zu lernen, wie man die Herausforderungen des Alltags erfolgreich meistern kann. Mit 'Balu und du' können Sie einen wichtigen Beitrag dazu leisten, Kinder auf ihrem Weg zu einer erfolgreichen Zukunft zu unterstützen. Werden Sie jetzt Pate und helfen Sie einem Kind dabei, sein volles Potenzial zu entfalten.",
    link: "https://www.balu-und-du.de/",
    postal_adress: 10179,
    target_groups: ["Senior", "Adolescent", "Family"],
  },
  {
    id: 4,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "'biffy Berlin' ist eine Patenschaftsorganisation, die Kinder und Jugendliche dabei unterstützt, sich zu selbstbewussten Persönlichkeiten zu entwickeln. Durch Vermittlung von freiwillig engagierten Erwachsenen, die Zeit und Zuwendung schenken, bauen Patenkind und Pate eine lebendige 1-zu-1 Beziehung auf. Unsere Koordinator*innen begleiten die Patenschaften und bieten Workshops, Gruppentreffen und individuelle Beratung an. Werden Sie jetzt Pate bei 'biffy Berlin' und unterstützen Sie Kinder und Jugendliche dabei, ihr volles Potenzial zu entfalten.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10178,
    target_groups: ["Senior", "Child (up to 12 years)", "Individual (Adult)"],
  },
  {
    id: 5,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Die 'Bundesarbeitsgemeinschaft Seniorenbüros' ist eine Patenschaftsorganisation, die sich auf die Förderung des bürgerschaftlichen Engagements älterer Menschen konzentriert. Durch Vermittlung von Engagement im lokalen Umfeld und die Organisation eigener Projekte, sowie Begleitung und Qualifizierung, schaffen sie angemessene Rahmenbedingungen für Senioren. Werden Sie jetzt Pate und unterstützen Sie ältere Menschen dabei, sich aktiv am gesellschaftlichen Leben zu beteiligen.",
    link: "https://seniorenbueros.org/",
    postal_adress: 10179,
    target_groups: ["Child (up to 12 years)", "Adolescent", "Student"],
  },
]

// This code fetches data from an API and displays it in a card format.
// The user can search for organizations by zip code.
// The API URL is passed in as a prop.

const OrganizationPage = ({ API_URL }) => {
  const { t, i18n } = useTranslation("common")

  const [searchArgs, setSearchArgs] = useState({
    zip_code: "",
    selectedTargetGroup: {},
  })

  const url = `test.com/${API_URL}/locals/match_results?zip_code=${
    searchArgs.zip_code || ""
  }?target_group=${searchArgs.selectedTargetGroup?.id || ""}`

  // function to filter localsData REMOVE IN PRODUCTION
  const filterLocalsData = (zipCode, targetGroup) => {
    if (!zipCode && !targetGroup) {
      return localsData
    }
    if (!zipCode) {
      return localsData.filter((org) => {
        return org.target_groups.includes(targetGroup)
      })
    }
    if (!targetGroup) {
      return localsData.filter((org) => {
        return org.postal_adress == parseInt(zipCode)
      })
    }
    return localsData.filter((org) => {
      return (
        org.postal_adress == parseInt(zipCode) &&
        org.target_groups.includes(targetGroup)
      )
    })
  }

  const { data, error, isLoading } = useSWR(
    url,
    (...args) => fetch(...args).then((res) => res.json()),
    {
      fallbackData: filterLocalsData(
        searchArgs.zip_code,
        searchArgs.selectedTargetGroup.name,
      ),
    },
  )

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-2xl font-bold sm:text-3xl">
              {t("locals_matching.heading")}
            </h2>
            <OrganizationPageSearch
              onSubmit={(data) => setSearchArgs(data)}
              API_URL={API_URL}
            />
          </Section>
        </div>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
          <main className="col-span-12 space-y-2">
            {data.length !== 0 ? (
              data.map((org) => {
                return (
                  <OrganizationCard key={org.id} org={org} API_URL={API_URL} />
                )
              })
            ) : (
              <Section>
                <p>{t("locals_matching.no_results")}</p>
              </Section>
            )}
          </main>
        </div>
      </Container>
    </main>
  )
}

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
})

export async function getStaticProps(ctx) {
  const API_URL = process.env.NEXT_PUBLIC_API_URL
  return {
    props: {
      ...(await serverSideTranslations(
        ctx?.params?.locale,
        ["common"],
        i18nextConfig,
      )),
      API_URL,
    },
  }
}

export default OrganizationPage
