import { InfoIcon } from "@/ui/icon";

export const Alert = ({ text, className = "", type = "info" }) => {
  if (type === "success") {
    return (
      <div className={`${className} rounded-md bg-green-50 p-4`}>
        <div className="flex">
          <div className="flex-shrink-0">
            <InfoIcon className={`h-6 w-6 text-green-400`} />
          </div>
          <div className="ml-3 rtl:mr-3">
            <p className={`text-base text-green-700`}>{text}</p>
          </div>
        </div>
      </div>
    );
  } else if (type === "error") {
    return (
      <div className={`${className} rounded-md bg-red-50 p-4`}>
        <div className="flex">
          <div className="flex-shrink-0">
            <InfoIcon className={`h-6 w-6 text-red-400`} />
          </div>
          <div className="ml-3 rtl:mr-3">
            <p className={`text-base text-red-700`}>{text}</p>
          </div>
        </div>
      </div>
    );
  } else {
    return (
      <div className={`${className} rounded-md bg-slate-50 p-4`}>
        <div className="flex">
          <div className="flex-shrink-0">
            <InfoIcon className={`h-6 w-6 text-slate-400`} />
          </div>
          <div className="ml-3 rtl:mr-3">
            <p className={`text-base text-slate-700`}>{text}</p>
          </div>
        </div>
      </div>
    );
  }
};
