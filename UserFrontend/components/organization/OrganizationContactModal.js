import { useState } from "react";

import Image from "next/image";

import HCaptcha from "@hcaptcha/react-hcaptcha";
import { useTranslation } from "next-i18next";
import { useForm } from "react-hook-form";

import { Alert } from "@/components/Alert";
import { Checkbox } from "@/components/Checkbox";
import { Input } from "@/components/Input";
import { Modal } from "@/components/Modal";
import { StaticI18nLink } from "@/components/StaticI18nLink";
import { LinkIcon, MapPinIcon, TargetGroupIcon } from "@/ui/icon";
import { LoadingSpinner } from "@/ui/spinner";

import PatenmatchLogoText from "@/public/logo_patenmatch_text.png";

export const OrganizationContactModal = ({
  org,
  API_URL,
  HCAPTCHA_KEY,
  searchTargetGroups,
  ...props
}) => {
  const { t, i18n } = useTranslation("common");

  const [isSubmitted, setIsSubmitted] = useState(false);
  const [isResponseOk, setIsResponseOk] = useState(undefined);
  const [token, setToken] = useState(null);

  const {
    register,
    handleSubmit,
    getValues,
    setValue,
    formState: { errors },
  } = useForm({ mode: "onChange" });

  const onSubmit = async (data) => {
    setIsSubmitted(true);

    const JSONdata = JSON.stringify({
      organization_id: org.id,
      first_name: data.first_name,
      last_name: data.last_name,
      email: data.email,
      zip_code: data.zip_code,
      spoken_languages: data.spoken_languages,
      language: i18n.language,
      captcha_token: token,
      target_groups: searchTargetGroups,
    });
    const endpoint = `${process.env.NEXT_PUBLIC_API_URL}/v1/locals/contact`;
    const options = {
      method: "POST",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/json",
      },
      body: JSONdata,
    };

    const response = await fetch(endpoint, options);

    if (response.ok != isResponseOk) {
      setIsResponseOk(response.ok);
    }

    if (process.env.NEXT_PUBLIC_ENABLE_TRACKING === "True") {
      _paq?.push([
        "FormAnalytics::trackFormSubmit",
        document.getElementById("locals-contact"),
      ]);
      _paq?.push([
        "FormAnalytics::trackFormConversion",
        document.getElementById("locals-contact"),
      ]);
      _paq.push(["trackGoal", 1]);
    }
  };

  return (
    <Modal {...props}>
      <div className="divide-y-2">
        <div className="pb-6">
          <div className="mt-4 grid grid-cols-12">
            <div className="relative col-span-8 h-20 w-20 p-1 md:col-span-2">
              {org.logo_url ? (
                <Image
                  src={org.logo_url}
                  alt={`${org.name} Logo`}
                  width={128}
                  height={128}
                  className="h-full w-full object-contain object-left"
                  unoptimized
                />
              ) : (
                <Image
                  src={PatenmatchLogoText}
                  alt="Patenmatch Logo"
                  unoptimized
                />
              )}
            </div>
            <div className="col-span-12 md:col-span-10">
              <h1 className="break-words text-2xl font-semibold">{org.name}</h1>
              <div className="h-2" />
              <div className="flex flex-col space-y-2 text-sm text-slate-500 md:flex-row md:space-y-0 md:space-x-6">
                <div
                  onClick={(e) => handleChildElementClick(e)}
                  className="flex cursor-pointer flex-row items-start space-x-2 hover:text-slate-700 md:items-center"
                >
                  <LinkIcon className="h-4 w-4 flex-none" />
                  <a href={org.website_url}>{t("website_label")}</a>
                </div>
                <div className="flex flex-row items-start space-x-2 md:items-center">
                  <MapPinIcon className="h-4 w-4 flex-none" />
                  <p>{org.address}</p>
                </div>
                <div className="flex flex-row items-start space-x-2 md:items-center">
                  <TargetGroupIcon className="h-4 w-4 flex-none" />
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
          {(!isSubmitted || isResponseOk === undefined) && (
            <>
              <p className="text-lg font-semibold">
                {t("locals_matching.sign_up")}
              </p>
              <form id="locals-contact" onSubmit={handleSubmit(onSubmit)}>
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
                      name="zip_code"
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
                      name="spoken_languages"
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
                    >
                      <StaticI18nLink href="/privacy">
                        <span className="cursor-pointer underline decoration-dotted decoration-1 underline-offset-4">
                          {t("privacy_policy")}
                        </span>
                      </StaticI18nLink>
                    </Checkbox>
                  </div>
                  <div className="col-span-2 my-3 flex flex-col items-center">
                    <HCaptcha
                      sitekey={process.env.NEXT_PUBLIC_HCAPTCHA_KEY}
                      languageOverride={i18n.language}
                      onVerify={(token) => {
                        setToken(token);
                        setValue("hCaptcha", true);
                      }}
                      {...register("hCaptcha", {
                        required: {
                          value: true,
                          message: "Please verify that you are not a robot",
                        },
                      })}
                    />
                    {errors["hCaptcha"] && (
                      <span className="block text-sm text-red-600">
                        {errors["hCaptcha"].message}
                      </span>
                    )}
                  </div>

                  <div className="col-span-2">
                    <button
                      type="submit"
                      className="inline-flex w-full items-center justify-center rounded-md bg-slate-700 px-3.5 py-2.5 font-semibold text-white shadow-sm hover:bg-slate-700/80"
                    >
                      {isSubmitted && (
                        <LoadingSpinner className="mr-2 h-4 w-4 text-slate-600" />
                      )}
                      {t("match_query.send")}
                    </button>
                  </div>
                </div>
              </form>
            </>
          )}
          {isSubmitted &&
            isResponseOk !== undefined &&
            (isResponseOk == true ? (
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
  );
};
