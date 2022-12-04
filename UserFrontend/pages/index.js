import i18nextConfig from "../next-i18next.config"
import { useEffect } from "react"
import { useRouter } from "next/router"

export const getStaticProps = () => {
  const { locales } = i18nextConfig.i18n
  return {
    props: {
      locales,
    },
  }
}

// const Index = ({ locales }) => {
//   const router = useRouter()

//   useEffect(() => {
//     for (const locale of locales) {
//       // eslint-disable-next-line no-undef
//       for (const lang of navigator.languages) {
//         if (lang.startsWith(locale)) {
//           router.replace("/" + locale)
//           return
//         }
//       }
//     }
//   }, [router, locales])

//   return <></>
// }

// export default Index

const Index = ({ locales }) => {
  const router = useRouter()

  useEffect(() => {
    // Use the find method to find the first locale that matches a
    // language in the navigator.languages array. If a match is found,
    // redirect to the corresponding locale.
    const selectedLocale = locales.find((locale) =>
      navigator.languages.some((lang) => lang.startsWith(locale)),
    )

    if (selectedLocale) {
      router.replace(`/${selectedLocale}`)
    }
  }, [router, locales])

  return <></>
}

export default Index
