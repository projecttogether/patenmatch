import { useTargetGroups } from "@/hooks/useTargetGroups"
import { ListboxControlled } from "@/components/Listbox"
import { useTranslation } from "next-i18next"
import { useForm, Controller } from "react-hook-form"
import { Input } from "@/components/Input"

export const OrganizationPageSearch = ({ onSubmit, API_URL }) => {
  const {
    t,
    i18n: { language },
  } = useTranslation("common")

  const {
    data: targetGroups,
    selectedTargetGroup,
    setSelectedTargetGroup,
  } = useTargetGroups(language, API_URL)

  const targetGroupsValues = targetGroups.map((targetGroup) => targetGroup.name)

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
  } = useForm()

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
              // required: {
              //   value: true,
              //   message: "A Zip code is required",
              // },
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
            defaultValue={targetGroups[0]}
            name="selectedTargetGroup"
            render={({ field: { onChange } }) => (
              <ListboxControlled
                values={targetGroups}
                selected={selectedTargetGroup}
                onChange={(e) => {
                  onChange(e)
                  setSelectedTargetGroup(e)
                }}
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
