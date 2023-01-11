import i18nextConfig from "@/next-i18next.config"
import { useTranslation } from "next-i18next"
import { serverSideTranslations } from "next-i18next/serverSideTranslations"
import { getI18nPaths } from "@/getI18nPaths"

import Container from "@/components/Container"
import Section from "@/components/Section"
import Modal from "@/components/Modal"
import { useState } from "react"
import { LinkIcon, MapPinIcon, TargetGroupIcon } from "@/ui/icon"
import { useForm, Controller } from "react-hook-form"
import { Listbox, Transition } from "@headlessui/react"

const localsData = [
  {
    id: 0,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://www.balu-und-du.de/",
    postal_adress: 10179,
    target_groups: ["Kinder", "Jugendliche", "Senioren"],
  },
  {
    id: 1,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Erwachsene"],
  },
  {
    id: 2,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Jugendliche", "Erwachsene", "Kinder"],
  },
  {
    id: 3,
    name: "Balu und du",
    logo: "/orgs/1.webp",
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Amet consectetur adipiscing elit ut. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://www.balu-und-du.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Jugendliche"],
  },
  {
    id: 4,
    name: "biffy berlin",
    logo: "/orgs/2.webp",
    description:
      "Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    link: "https://www.biffy-berlin.de/",
    postal_adress: 10179,
    target_groups: ["Senioren", "Kinder", "Erwachsene"],
  },
  {
    id: 5,
    name: "Bundesarbeitsgemeinschaft Seniorenbüros",
    logo: "/orgs/3.webp",
    description:
      "Amet consectetur adipiscing elit ut. Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Purus in massa tempor nec feugiat nisl. Pulvinar neque laoreet suspendisse interdum consectetur libero. Ut diam quam nulla porttitor.",
    link: "https://seniorenbueros.org/",
    postal_adress: 10179,
    target_groups: ["Erwachsene", "Jugendliche"],
  },
]

const OrganizationCard = ({ local }) => {
  const [isHovered, setIsHovered] = useState(false)
  const [isExpanded, setIsExpanded] = useState(false)
  const [selected, setSelected] = useState(false)

  const handleChildElementClick = (e) => {
    e.stopPropagation()
  }

  return (
    <Section
      key={local.id}
      onClick={() => setSelected(!selected)}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
      className={
        "cursor-pointer text-left focus-visible:outline-none lg:duration-75 lg:ease-linear"
      }
    >
      <div className="grid grid-cols-8 gap-1 lg:gap-8">
        <div className="col-span-8 h-20 w-20 bg-white p-1 lg:col-span-1">
          <img
            src={local.logo}
            alt="Logo"
            layout="responsive"
            className="h-full w-full object-contain object-left"
          />
        </div>
        <div className="col-span-7">
          <h1
            className={`${
              isHovered ? "underline decoration-2 underline-offset-2" : ""
            } break-words text-2xl font-bold`}
          >
            {local.name}
          </h1>
          <div className="h-2" />
          <div className="flex flex-col space-y-2 text-sm text-slate-500 md:flex-row md:space-y-0 md:space-x-6">
            <div
              onClick={(e) => handleChildElementClick(e)}
              className="flex cursor-pointer flex-row items-center space-x-2 hover:text-slate-700"
            >
              <LinkIcon className="h-4 w-4" />
              <a href={local.link}>Webseite</a>
            </div>
            <div className="flex flex-row items-center space-x-2">
              <MapPinIcon className="h-4 w-4" />
              <p>{local.postal_adress}</p>
            </div>
            <div className="flex flex-row items-center space-x-2">
              <TargetGroupIcon className="h-4 w-4" />
              <p>{local.target_groups.join(", ")}</p>
            </div>
          </div>
          <div className="h-2" />
          <p className={`w-full ${!isExpanded ? "line-clamp-2" : ""}`}>
            {local.description}
          </p>
          {!isExpanded && (
            <button
              type="button"
              className="inline-block text-sm font-semibold leading-6 text-slate-500 hover:text-slate-700 active:text-slate-900"
              onClick={() => setIsExpanded(true)}
            >
              Mehr anzeigen
            </button>
          )}
        </div>
      </div>
      {selected && (
        <OrganizationContactModal
          title={`Jetzt anmelden bei ${local.name}`}
          text="Das ist ein Text. Hier könnten wir zum Beispiel beschreiben, wie eine Anmeldung bei der Organisation funktioniert. Darüberhinaus können wir auch noch den Prozess beschreiben."
          callback={() => setSelected(false)}
        />
      )}
    </Section>
  )
}

export const OrganizationContactModal = (props) => {
  const { t } = useTranslation("common")
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm()
  const onSubmit = (data) => console.log(data)

  return (
    <Modal {...props}>
      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="space-y-4 pt-4">
          <div>
            <div className="flex justify-between">
              <label
                htmlFor="email"
                className="block text-sm font-medium text-gray-700"
              >
                {t("match_query.email")}*
              </label>
            </div>
            <input
              type="email"
              name="email"
              id="email"
              autoComplete="given-name"
              {...register("email", {
                required: { value: true, message: "An E-Mail is required" },
              })}
              className={`${
                errors.email
                  ? "border-red-500 focus:border-red-500 focus:ring-red-500"
                  : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
              } mt-1 block w-full rounded-md shadow-sm sm:text-sm`}
            />
            {errors.email && (
              <span className="mt-1 block text-sm text-red-700">
                {errors.email.message}
              </span>
            )}
          </div>
          <div>
            <label
              htmlFor="postal_address"
              className="block text-sm font-medium text-gray-700"
            >
              {t("match_query.zip_code")}
            </label>
            <input
              type="text"
              name="postal_address"
              id="postal_address"
              autoComplete="given-name"
              {...register("postal_address", {
                required: {
                  value: true,
                  message: "A Postal address is required",
                },
                pattern: {
                  value: /\d{5}/,
                  message: "A valid postal address is required (e.g. 10179)",
                },
              })}
              className={`${
                errors.postal_address
                  ? "border-red-500 focus:border-red-500 focus:ring-red-500"
                  : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
              } mt-1 block w-full rounded-md shadow-sm sm:text-sm`}
            />
            {errors.postal_address && (
              <span className="mt-1 block text-sm text-red-700">
                {errors.postal_address.message}
              </span>
            )}
          </div>

          <div className="mt-2">
            <p className="text-lg text-gray-500">
              Indem du hier auf abschicken klickst, wird ein sehr wichtiger
              Prozess angestoßen.
            </p>
            <div className="mt-4">
              <button
                type="submit"
                className="inline-flex justify-center rounded-md border border-transparent bg-slate-200 px-4 py-2 text-lg font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-slate-500 focus-visible:ring-offset-2"
              >
                Submit
              </button>
            </div>
          </div>
        </div>
      </form>
    </Modal>
  )
}

const ListboxComponentTest = ({ selected, values, label_text, ...props }) => {
  return (
    <Listbox as="div" className="text-base" {...props}>
      <div className="relative">
        <Listbox.Label className="absolute -top-6">{label_text}</Listbox.Label>
        <Listbox.Button className="relative w-full cursor-pointer rounded-md border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right ">
          <span className="block truncate">{selected}</span>
        </Listbox.Button>
        <Listbox.Options className="absolute mt-1 max-h-60 w-full overflow-auto rounded-md bg-white shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none ">
          {values.map((target_group) => (
            <Listbox.Option key={target_group} value={target_group}>
              {({ active }) => (
                <div
                  className={`${
                    active ? "bg-slate-100 text-slate-600" : "text-black"
                  } relative cursor-default select-none py-2 px-3`}
                >
                  <span className="block truncate font-normal">
                    {target_group}
                  </span>
                </div>
              )}
            </Listbox.Option>
          ))}
        </Listbox.Options>
      </div>
    </Listbox>
  )
}

const InputTest = ({
  name,
  labelText,
  register,
  registerOptions,
  errors,
  className,
  ...props
}) => {
  return (
    <div className="relative">
      <label htmlFor={name} className="absolute -top-6">
        {labelText}
      </label>
      <input
        type="text"
        name={name}
        id={name}
        autoComplete="given-name"
        {...register(name, registerOptions)}
        className={`${
          errors[name]
            ? "border-red-300 focus:border-red-500 focus:outline-none focus:ring-red-500"
            : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
        } ${className} rounded-md shadow-sm`}
      />
      {errors[name] && (
        <span className="mt-2 block text-sm text-red-600">
          {errors[name].message}
        </span>
      )}
    </div>
  )
}

const OrganizationPageSearch = () => {
  const targetGroups = ["Adults", "Children", "Families"]
  const [selectedTargetGroup, setSelectedTargetGroup] = useState(
    targetGroups[0],
  )

  const { t } = useTranslation("common")
  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
  } = useForm()
  const onSubmit = (data) => console.log(data)

  return (
    <form onSubmit={handleSubmit(onSubmit)}>
      <div className="flex flex-row space-x-4 pt-10">
        <div className="">
          <InputTest
            name="zip_code"
            labelText={t("match_query.zip_code")}
            register={register}
            errors={errors}
            registerOptions={{
              required: {
                value: true,
                message: "A Zip code is required",
              },
              pattern: {
                value: /\d{5}/,
                message: "A valid Zip code is required (e.g. 10179)",
              },
            }}
            className="w-full"
          />
        </div>
        <Controller
          control={control}
          defaultValue={targetGroups[0]}
          name="selectedTargetGroup"
          render={({ field: { onChange } }) => (
            <ListboxComponentTest
              values={targetGroups}
              selected={selectedTargetGroup}
              onChange={(e) => {
                onChange(e)
                setSelectedTargetGroup(e)
              }}
              label_text="Target Group"
              className="w-full"
            />
          )}
        />

        <div className="items-center justify-center">
          <button
            type="submit"
            className="rounded-md border border-transparent bg-slate-200 px-4 py-2 text-slate-900 hover:bg-slate-300"
          >
            Search
          </button>
        </div>
      </div>
    </form>
  )
}

const OrganizationPage = () => {
  const { t, i18n } = useTranslation("common")

  return (
    <main dir={i18n.dir(i18n.language)}>
      <Container>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:max-w-7xl lg:px-8">
          <Section>
            <h2 className="text-lg font-bold sm:text-2xl">
              Finde jetzt die passende Organisation für dich!
            </h2>
            <OrganizationPageSearch />
          </Section>
        </div>
        <div className="mx-auto mt-4 max-w-4xl sm:px-6 lg:grid lg:max-w-7xl lg:grid-cols-12 lg:gap-2 lg:px-8">
          <main className="col-span-12 space-y-2">
            {localsData.map((local) => {
              return <OrganizationCard key={local.id} local={local} />
            })}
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

export const getStaticProps = async (ctx) => ({
  props: {
    ...(await serverSideTranslations(
      ctx?.params?.locale,
      ["common"],
      i18nextConfig,
    )),
  },
})

export default OrganizationPage
