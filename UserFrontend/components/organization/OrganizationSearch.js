import { useTranslation } from "next-i18next"
import { Controller, useForm } from "react-hook-form"

import { useTargetGroups } from "@/hooks/useTargetGroups"

import { Input } from "@/components/Input"
import { ListboxMultipleControlled } from "@/components/Listbox"

export const OrganizationPageSearch = ({ onSubmit, API_URL }) => {
  const {
    t,
    i18n: { language },
  } = useTranslation("common")

  const { data: targetGroups } = useTargetGroups(language, API_URL)

  const fallbackTargetGroups = [
    {
      id: 0,
      name: "Family",
      description:
        "You are looking for companionship and support in various matters for your, or a, family.",
    },
    {
      id: 1,
      name: "Child (up to 12 years)",
      description:
        "You are looking for a peer for a child, who will assist and support with schoolwork, reading, and social relationships.",
    },
    {
      id: 2,
      name: "Senior",
      description:
        "You are looking for a peer who take care of the arrival process of seniors in Germany.",
    },
    {
      id: 3,
      name: "Individual (Adult)",
      description:
        "As an adult, you are looking for a person who can help you with daily challenges within the arrival process in Germany but also to build new social contacts and friendships.",
    },
    {
      id: 4,
      name: "Adolescent",
      description:
        "As an adolescent, your peer will help you arrive and make friends in the best way possible.",
    },
    {
      id: 5,
      name: "Student",
      description:
        "As a student, you will be supported in your daily studies and in making friends, so that your time at the university will be more fun.",
    },
  ]

  const defaultValues = { multiSelectTargetGroup: [] }

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
  } = useForm({
    mode: "onChange",
    defaultValues,
  })

  return (
    <form onSubmit={handleSubmit(onSubmit)}>
      <div className="mt-4 grid grid-cols-12 gap-3">
        <div className="col-span-12 md:col-span-5">
          <Input
            name="zip_code"
            labelText={t("match_query.zip_code")}
            register={register}
            errors={errors}
            className="w-full"
            registerOptions={{
              pattern: {
                value: /\d{5}/,
                message: t("locals_matching.zip_code_validation_2"),
              },
            }}
          />
        </div>
        <div className="col-span-12 md:col-span-5">
          <Controller
            control={control}
            name="multiSelectTargetGroup"
            render={({ field }) => (
              <ListboxMultipleControlled
                selectedValues={field.value}
                options={targetGroups || fallbackTargetGroups}
                onChange={(newSelected) => {
                  console.log("Listbox callback onChange: ", newSelected)
                  field.onChange(newSelected)
                }}
                name={field.name}
                label_text={t("locals_matching.target_group")}
              />
            )}
          />
        </div>

        <div className="col-span-12 md:col-span-2 md:mt-5 md:items-center md:justify-self-end">
          <button
            type="submit"
            className="w-full rounded-md border border-transparent bg-slate-200 px-4 py-2 text-slate-900 hover:bg-slate-300"
          >
            {t("locals_matching.search_button")}
          </button>
        </div>
      </div>
    </form>
  )
}
