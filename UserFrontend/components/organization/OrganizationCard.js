import { useState } from "react";

import Image from "next/image";

import { useTranslation } from "next-i18next";

import { OrganizationContactModal } from "@/components/organization/OrganizationContactModal";
import { Section } from "@/components/Section";
import { LinkIcon, MapPinIcon, TargetGroupIcon } from "@/ui/icon";

import PatenmatchLogoText from "@/public/logo_patenmatch_text.png";

export const OrganizationCard = ({ org, ...props }) => {
  const { t, i18n } = useTranslation("common");

  const [isHovered, setIsHovered] = useState(false);
  const [selected, setSelected] = useState(false);

  const handleChildElementClick = (e) => {
    e.stopPropagation();
  };

  return (
    <Section
      key={org.id}
      onClick={() => setSelected(!selected)}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
      className={`${
        isHovered ? "bg-slate-50" : "bg-white"
      } cursor-pointer text-left ring-1 ring-slate-900/10 focus-visible:outline-none lg:duration-75 lg:ease-linear`}
    >
      <div className="grid grid-cols-8 gap-1 lg:gap-8">
        <div className="relative z-0 col-span-8 h-20 w-20 p-1 lg:col-span-1">
          {org.logo_url ? (
            <Image
              src={org.logo_url}
              alt={`${org.name} Logo`}
              className="h-full w-full object-contain object-left"
              width={128}
              height={128}
              unoptimized
            />
          ) : (
            <Image src={PatenmatchLogoText} alt="Patenmatch Logo" unoptimized />
          )}
        </div>
        <div className="col-span-7">
          <h1 className="break-words text-2xl font-bold">{org.name}</h1>
          <div className="h-2" />
          <div className="flex flex-col space-y-2 text-sm text-slate-500 sm:flex-row sm:space-y-0 sm:space-x-6">
            <div
              onClick={(e) => handleChildElementClick(e)}
              className="flex cursor-pointer flex-row items-center space-x-2 hover:text-slate-700"
            >
              <LinkIcon className="h-4 w-4 flex-none" />
              <a href={org.website_url}>{t("locals_matching.card.website")}</a>
            </div>
            <div className="flex flex-row items-center space-x-2">
              <MapPinIcon className="h-4 w-4 flex-none" />
              <p>{org.address}</p>
            </div>
            <div className="flex flex-row items-center space-x-2">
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
          <div className="h-2" />
          <p className={`w-full line-clamp-2`}>{org.info_text}</p>
        </div>
      </div>
      {selected && (
        <OrganizationContactModal
          title=""
          onClose={() => {
            setSelected(false);
            setIsHovered(false);
          }}
          org={org}
          API_URL={props.API_URL}
          HCAPTCHA_KEY={props.HCAPTCHA_KEY}
          searchTargetGroups={props.searchTargetGroups || []}
        />
      )}
    </Section>
  );
};
