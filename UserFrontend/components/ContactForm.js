import { useEffect, useState } from "react";

import { Listbox } from "@headlessui/react";

import { Modal } from "@/components/Modal";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { DownArrowIcon } from "@/ui/icon";
import { useTargetGroups } from "@/hooks/useTargetGroups";
import { useTranslation } from "next-i18next";

import { InfoIcon } from "@/ui/icon";

export const ContactForm = () => {
  const {
    t,
    i18n: { language },
  } = useTranslation("common");
  const INTEGRATION_NAME = "patenmatch.de";

  // Runs when component mounted, needed because 'window' is only defined when component finished mounting
  useEffect(() => {
    setFormData((prevState) => ({
      ...prevState,
      integration_name: INTEGRATION_NAME,
      integration_url: window.location.href, // Refers to this page, should not contain irrelevant query parameters
      redirect_url: window.location.href, // URL to redirect to after the email has been confirmed. Currently redirects back to the current page
    }));
  }, []);

  const { data: targetGroups } = useTargetGroups(
    language,
    process.env.NEXT_PUBLIC_API_URL,
  );

  const [submissionState, setSubmissionState] = useState(undefined);

  const [formData, setFormData] = useState({
    first_name: "",
    last_name: "",
    email: "",
    postal_address: "",
    target_group: targetGroups[0].id || 0,
    language: language,
    accept_privacy_policy: false,
  });

  const handleSubmit = async (event) => {
    event.preventDefault(); // Stop the form from submitting and refreshing the page.
    const API_URL = process.env.NEXT_PUBLIC_API_URL;

    if (formData.accept_privacy_policy == false) {
      setSubmissionState("acceptPrivacyPolicyNotice");
    } else {
      const JSONdata = JSON.stringify(formData);
      const endpoint = `${API_URL}/v1/match_query?redirect_url=${formData.redirect_url}`;
      const options = {
        method: "POST",
        headers: {
          Accept: "application/json",
          "Content-Type": "application/json",
        },
        body: JSONdata,
      };

      const res = await fetch(endpoint, options);

      res.ok === true
        ? setSubmissionState("success")
        : setSubmissionState("notsuccess");

      if (process.env.NEXT_PUBLIC_ENABLE_TRACKING === "True") {
        _paq?.push([
          "FormAnalytics::trackFormSubmit",
          document.getElementById("newcomer-contact"),
        ]);
        _paq?.push([
          "FormAnalytics::trackFormConversion",
          document.getElementById("newcomer-contact"),
        ]);
        _paq.push(["trackGoal", 3]);
      }
    }
  };

  // Feedback Modal that is shown after form submission
  const SubmissionFeedbackModal = ({ submissionState, submissionEmail, t }) => {
    if (submissionState) {
      return submissionState === "success" ? (
        <Modal
          title={t("match_query.successfully_sent", {
            email: submissionEmail,
          })}
          onClose={() => setSubmissionState(undefined)}
        />
      ) : (
        <Modal
          title={t("match_query.error_input")}
          onClose={() => setSubmissionState(undefined)}
        />
      );
    } else {
      return null;
    }
  };

  return (
    <div className="w-full">
      <form id="newcomer-contact" onSubmit={handleSubmit}>
        <div className="grid grid-cols-4 gap-6">
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="first_name"
              className="block text-base font-medium text-gray-700"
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
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-base"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="last_name"
              className="block text-base font-medium text-gray-700"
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
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-base"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
            <div className="flex justify-between">
              <label
                htmlFor="email"
                className="block text-base font-medium text-gray-700"
              >
                {t("match_query.email")}
              </label>
            </div>
            <input
              type="email"
              name="email"
              id="email"
              autoComplete="given-name"
              onChange={(e) =>
                setFormData({
                  ...formData,
                  email: e.target.value,
                })
              }
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-base"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
            <label
              htmlFor="postal_address"
              className="block text-base font-medium text-gray-700"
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
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-base"
            />
          </div>
          <div className="col-span-4 md:col-span-4">
            <label
              htmlFor="target_group"
              className="block text-base font-medium text-gray-700"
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
                <Listbox.Button className="relative w-full cursor-pointer rounded-md  border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right sm:text-base">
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
                    <DownArrowIcon className="h-5 w-5" />
                  </span>
                </Listbox.Button>

                <Listbox.Options className="absolute mt-1 max-h-60 w-full overflow-auto rounded-md bg-white  text-base shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none sm:text-base">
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
            <div className="inline text-base text-gray-500">
              {targetGroups
                .filter(
                  (targetGroup) => targetGroup.id === formData.target_group,
                )
                .map((targetGroup) => (
                  <div
                    key={targetGroup.id}
                    className="inline-flex items-start space-x-1 pt-2 sm:items-center"
                  >
                    <InfoIcon className="h-5 w-5 flex-none" />
                    <span>{targetGroup.description}</span>
                  </div>
                ))}
            </div>
          </div>
          <fieldset className="col-span-4 md:col-span-4">
            <div className="space-y-4 ">
              <div className="flex items-start space-x-2 sm:space-x-1">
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
                  className="mt-1 h-5 w-5 cursor-pointer rounded border-gray-300 text-slate-600 focus:ring-slate-500 sm:h-4 sm:w-4"
                />
                <div className="text-base">
                  <label
                    htmlFor="accept_privacy_policy"
                    className="cursor-pointer font-medium text-gray-700 underline decoration-dotted decoration-1 underline-offset-4"
                  >
                    <StaticI18nLink href="/privacy">
                      {t("privacy_policy")}
                    </StaticI18nLink>
                  </label>
                </div>
              </div>
            </div>
          </fieldset>
        </div>
        <div className="pt-6 text-center sm:text-right">
          <button
            type="submit"
            className="w-full rounded-md bg-slate-700 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-700/80 hover:bg-slate-700 sm:w-auto"
          >
            {t("match_query.send")}
          </button>
        </div>
        <SubmissionFeedbackModal
          submissionState={submissionState}
          submissionEmail={formData.email}
          t={t}
        />
      </form>
    </div>
  );
};
