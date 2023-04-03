import { useTranslation } from "next-i18next";
import { Controller, useForm } from "react-hook-form";

import { Input } from "@/components/Input";
import { MultiselectUncontrolled } from "@/components/Listbox";
import { useTargetGroups } from "@/hooks/useTargetGroups";

export const OrganizationPageSearch = ({ onSubmit, API_URL }) => {
  const {
    t,
    i18n: { language },
  } = useTranslation("common");

  const { data: targetGroups } = useTargetGroups(
    language,
    process.env.NEXT_PUBLIC_API_URL,
  );

  const defaultValues = { zip_code: "10179", multiSelectTargetGroup: [] };

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
  } = useForm({
    mode: "onChange",
    defaultValues,
  });

  return (
    <form
      id="locals-search"
      data-matomo-form-id="locals-search"
      onSubmit={handleSubmit(onSubmit)}
    >
      <div className="grid grid-cols-12 gap-3">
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
              <MultiselectUncontrolled
                selectedValues={field.value}
                options={targetGroups}
                onChange={(newSelected) => {
                  field.onChange(newSelected);
                }}
                name={field.name}
                label_text={t("locals_matching.target_group")}
                help_text={t("locals_matching.target_group_notice")}
              />
            )}
          />
        </div>

        <div className="col-span-12 md:col-span-2 md:mt-5 md:items-stretch">
          <button
            type="submit"
            className="w-full rounded-md bg-slate-700 px-3.5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-slate-700/80"
          >
            {t("locals_matching.search_button")}
          </button>
        </div>
      </div>
    </form>
  );
};
