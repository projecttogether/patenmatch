import { StaticI18nLink } from "../components/StaticI18nLink"
import { Listbox } from "@headlessui/react"
import Modal from "./Modal"

import { Trans } from "next-i18next"

import { useState } from "react"
import { useEffect } from "react"

const ContactForm = ({ targetGroups, language, t }) => {
  const API_URL = "https://api.staging.patenmatch.de"
  const INTEGRATION_NAME = "integration-example"

  // Runs when component mounted, needed bc window is only defined when component finished mounting
  useEffect(() => {
    setFormData((prevState) => ({
      ...prevState,
      integration_name: INTEGRATION_NAME,
      integration_url: window.location.href, // Refers to this page, should not contain irrelevant query parameters
      redirect_url: window.location.href, // URL to redirect to after the email has been confirmed. Currently redirects back to the current page
    }))
  }, [])

  const [submissionState, setSubmissionState] = useState(undefined)

  const [formData, setFormData] = useState({
    first_name: "",
    last_name: "",
    email: "",
    postal_address: "",
    target_group: targetGroups[0].id || 0,
    language: language,
    accept_privacy_policy: false,
  })

  const handleSubmit = async (event) => {
    event.preventDefault() // Stop the form from submitting and refreshing the page.

    if (formData.accept_privacy_policy == false) {
      setSubmissionState("acceptPrivacyPolicyNotice")
    } else {
      const JSONdata = JSON.stringify(formData)
      const endpoint = `${API_URL}/v1/match_query?redirect_url=${formData.redirect_url}`
      const options = {
        method: "POST",
        headers: {
          Accept: "application/json",
          "Content-Type": "application/json",
        },
        body: JSONdata,
      }

      const response = await fetch(endpoint, options)
      const result = await response

      result.ok === true
        ? setSubmissionState("success")
        : setSubmissionState("notsuccess")
    }
  }

  const SubmissionFeedbackText = ({ state, t }) => {
    if (state) {
      const successState = state
      return successState === "success" ? (
        <Modal
          title={t("match_query.successfully_sent")}
          text=""
          callback={() => setSubmissionState(undefined)}
        />
      ) : (
        <Modal
          title={t("match_query.error_input")}
          text=""
          callback={() => setSubmissionState(undefined)}
        />
      )
    } else {
      return null
    }
  }

  const DownArrowIcon = () => (
    <svg
      xmlns="http://www.w3.org/2000/svg"
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth="2.5"
      stroke="currentColor"
      className="h-4 text-slate-500"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M19.5 8.25l-7.5 7.5-7.5-7.5"
      />
    </svg>
  )

  return (
    <div className="w-full">
      <form onSubmit={handleSubmit}>
        <div className="grid grid-cols-4 gap-6">
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="first_name"
              className="block text-sm font-medium text-gray-700"
            >
              {t("match_query.first_name")}
            </label>
            <input
              type="text"
              name="first_name"
              id="first_name"
              autoComplete="given-name"
              onChange={(e) =>
                setFormData({
                  ...formData,
                  first_name: e.target.value,
                })
              }
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="last_name"
              className="block text-sm font-medium text-gray-700"
            >
              {t("match_query.last_name")}
            </label>
            <input
              type="text"
              name="last_name"
              id="last_name"
              autoComplete="given-name"
              onChange={(e) =>
                setFormData({
                  ...formData,
                  last_name: e.target.value,
                })
              }
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
            <div className="flex justify-between">
              <label
                htmlFor="email"
                className="block text-sm font-medium text-gray-700"
              >
                {t("match_query.email")}
              </label>
            </div>
            <input
              type="text"
              name="email"
              id="email"
              autoComplete="given-name"
              onChange={(e) =>
                setFormData({
                  ...formData,
                  email: e.target.value,
                })
              }
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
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
              pattern="[0-9]{0,5}"
              autoComplete="given-name"
              onChange={(e) =>
                setFormData({
                  ...formData,
                  postal_address: e.target.value,
                })
              }
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
            <label
              htmlFor="target_group"
              className="block text-sm font-medium text-gray-700"
            >
              {t("match_query.whom_seek")}
            </label>

            <Listbox
              name="target_group"
              id="target_group"
              value={formData.target_group}
              onChange={(e) => setFormData({ ...formData, target_group: e })}
            >
              <div className="relative mt-1">
                <Listbox.Button className="relative w-full cursor-pointer rounded-md  border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right sm:text-sm">
                  <span className="block truncate">
                    {targetGroups
                      .filter(
                        (targetGroup) =>
                          targetGroup.id === formData.target_group,
                      )
                      .map((targetGroup) => (
                        <span key={targetGroup.id}>{targetGroup.name}</span>
                      ))}
                  </span>
                  <span className="pointer-events-none absolute inset-y-0 right-0 flex items-center pr-2">
                    <DownArrowIcon />
                  </span>
                </Listbox.Button>

                <Listbox.Options className="absolute mt-1 max-h-60 w-full overflow-auto rounded-md bg-white  text-base shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none sm:text-sm">
                  {targetGroups.map((targetGroup) => (
                    <Listbox.Option
                      key={targetGroup.id}
                      className={({ active }) =>
                        `relative cursor-default select-none px-3 py-2 ${
                          active ? "bg-slate-100 text-slate-600" : "text-black"
                        }`
                      }
                      value={targetGroup.id}
                    >
                      {targetGroup.name}
                    </Listbox.Option>
                  ))}
                </Listbox.Options>
              </div>
            </Listbox>
            <div className="inline pt-2 text-sm text-gray-500">
              {targetGroups
                .filter(
                  (targetGroup) => targetGroup.id === formData.target_group,
                )
                .map((targetGroup) => (
                  <span key={targetGroup.id}>{targetGroup.description}</span>
                ))}
            </div>
          </div>
          <fieldset className="col-span-4 md:col-span-4">
            <div className="space-y-4 ">
              <div className="flex items-start">
                <div className="flex h-5 items-center">
                  <input
                    id="accept_privacy_policy"
                    name="accept_privacy_policy"
                    type="checkbox"
                    value={formData.accept_privacy_policy}
                    onChange={() =>
                      setFormData({
                        ...formData,
                        accept_privacy_policy: !formData.accept_privacy_policy,
                      })
                    }
                    className="h-4 w-4 cursor-pointer rounded border-gray-300 text-slate-600 focus:ring-slate-500"
                  />
                </div>
                <div className="text-sm ltr:ml-3 rtl:mr-3">
                  <label
                    htmlFor="accept_privacy_policy"
                    className="font-medium text-gray-700"
                  >
                    I agree to the{" "}
                    <StaticI18nLink href="/privacy">
                      <span className="cursor-pointer underline">
                        privacy policy
                      </span>
                    </StaticI18nLink>{" "}
                    and consent to the data I have entered being processed and
                    forwarded to third parties (tandem organizations).
                    {/* Hiermit stimme ich der{" "}
                    <StaticI18nLink href="/datenschutz">
                      <span className="cursor-pointer underline">
                        Datenschutzerklärung
                      </span>
                    </StaticI18nLink>{" "}
                    zu und bin damit einverstanden, dass die von mir
                    eingegebenen Daten verarbeitet und an Dritte
                    (Patenschaftsorganisationen) weitergeleitet werden. */}
                  </label>
                </div>
              </div>
            </div>
          </fieldset>
        </div>
        <div className="py-3 text-center sm:text-right">
          <button
            type="submit"
            className="inline-flex w-full justify-center rounded-md bg-slate-600 py-2 px-12 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 md:w-6"
          >
            {t("match_query.send")}
          </button>
        </div>
        <SubmissionFeedbackText state={submissionState} t={t} />
      </form>
    </div>
  )
}

export default ContactForm
