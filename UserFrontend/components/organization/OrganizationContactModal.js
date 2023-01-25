import { useState } from "react"
import { useTranslation } from "next-i18next"
import { useForm } from "react-hook-form"
import Modal from "@/components/Modal"
import { LinkIcon, MapPinIcon, TargetGroupIcon } from "@/ui/icon"
import { Input } from "@/components/Input"
import { Checkbox } from "@/components/Checkbox"
import { Alert } from "@/components/Alert"

export const OrganizationContactModal = ({ org, API_URL, ...props }) => {
  const { t } = useTranslation("common")

  const [isSubmitted, setIsSubmitted] = useState(false)
  const [isResponseOk, setIsResponseOk] = useState(false)

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm()

  const onSubmit = async (data) => {
    setIsSubmitted(true)

    const JSONdata = JSON.stringify(data)
    const endpoint = `${API_URL}/v1/locals/match_results?zip_code=${
      data.postal_address || ""
    }&target_group=${data.target_group || ""}`
    const options = {
      method: "POST",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/json",
      },
      body: JSONdata,
    }

    const response = await fetch(endpoint, options)

    if (response.ok != isResponseOk) {
      setIsResponseOk(response.ok)
    }
  }

  return (
    <Modal {...props}>
      <div className="divide-y-2">
        <div className="pb-6">
          <div className="mt-4 grid grid-cols-12">
            <div className="col-span-8 h-20 w-20 p-1 md:col-span-2">
              <img
                src={org.logo_url}
                alt="Logo"
                layout="responsive"
                className="h-full w-full object-contain object-left"
              />
            </div>
            <div className="col-span-12 md:col-span-10">
              <h1 className="break-words text-2xl font-semibold">{org.name}</h1>
              <div className="h-2" />
              <div className="flex flex-col space-y-2 text-sm text-slate-500 md:flex-row md:space-y-0 md:space-x-6">
                <div
                  onClick={(e) => handleChildElementClick(e)}
                  className="flex cursor-pointer flex-row items-start space-x-2 hover:text-slate-700 md:items-center"
                >
                  <LinkIcon className="h-4 w-4" />
                  <a href={org.website_url}>{t("website_label")}</a>
                </div>
                <div className="flex flex-row items-start space-x-2 md:items-center">
                  <MapPinIcon className="h-4 w-4" />
                  <p>{org.address}</p>
                </div>
                <div className="flex flex-row items-start space-x-2 md:items-center">
                  <TargetGroupIcon className="h-4 w-4" />
                  <p>
                    {org.target_groups
                      .map((target_group) =>
                        t(`target_group.title.${target_group}`),
                      )
                      .join(", ")}
                  </p>
                </div>
              </div>
            </div>
          </div>
          <div className="h-2" />
          <p className="w-full">{org.info_text}</p>
        </div>
        <div>
          <div className="h-4 " />
          {!isSubmitted && (
            <>
              <p className="text-lg font-semibold">
                {t("locals_matching.sign_up")}
              </p>
              <form onSubmit={handleSubmit(onSubmit)}>
                <div className="grid grid-cols-2 gap-4 pt-4">
                  <div className="col-span-2 md:col-span-1">
                    <Input
                      name="first_name"
                      labelText={t("match_query.first_name")}
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.first_name_validation"),
                        },
                      }}
                    />
                  </div>
                  <div className="col-span-2 md:col-span-1">
                    <Input
                      name="last_name"
                      labelText={t("match_query.last_name")}
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.last_name_validation"),
                        },
                      }}
                    />
                  </div>
                  <div className="col-span-2 md:col-span-1">
                    <Input
                      name="email"
                      labelText={t("match_query.email")}
                      type="email"
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.email_validation"),
                        },
                      }}
                    />
                  </div>
                  <div className="col-span-2 md:col-span-1">
                    <Input
                      name="postal_address"
                      labelText={t("match_query.zip_code")}
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.zip_code_validation_1"),
                        },
                        pattern: {
                          value: /\d{5}/,
                          message: t("locals_matching.zip_code_validation_2"),
                        },
                      }}
                    />
                  </div>
                  <div className="col-span-2">
                    <Input
                      name="languages"
                      labelText={t("locals_matching.languages")}
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.languages_validation"),
                        },
                      }}
                    />
                  </div>
                  <div className="col-span-2">
                    <Checkbox
                      name="privacy_policy"
                      labelText={t("match_query.accept_privacy_policy")}
                      register={register}
                      errors={errors}
                      className="w-full"
                      registerOptions={{
                        required: {
                          value: true,
                          message: t("locals_matching.privacy_validation"),
                        },
                      }}
                    />
                  </div>

                  <div className="col-span-2">
                    {/* <p className="text-gray-500">
                      Indem du hier auf abschicken klickst, wird ein sehr
                      wichtiger Prozess angestoßen.
                    </p> */}
                    <div className="mt-4">
                      <button
                        type="submit"
                        className="inline-flex justify-center rounded-md border border-transparent bg-slate-200 px-4 py-2 font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-slate-500 focus-visible:ring-offset-2"
                      >
                        {t("match_query.send")}
                      </button>
                    </div>
                  </div>
                </div>
              </form>
            </>
          )}
          {isSubmitted &&
            (isResponseOk ? (
              <Alert
                type="success"
                text={t("locals_matching.request_success", {
                  org: org.name,
                })}
              />
            ) : (
              <Alert type="error" text={t("locals_matching.request_error")} />
            ))}
        </div>
      </div>
    </Modal>
  )
}
