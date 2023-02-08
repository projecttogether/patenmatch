import { useRef } from "react";

import { Listbox } from "@headlessui/react";

import { CheckIcon, DownArrowIcon } from "@/ui/icon";

export const ListboxControlled = ({
  selected,
  values,
  label_text,
  ...props
}) => {
  return (
    <Listbox as="div" className="text-base" {...props}>
      <div className="relative">
        <Listbox.Label className="block text-sm font-medium text-gray-700">
          {label_text}
        </Listbox.Label>
        <Listbox.Button className="relative w-full cursor-pointer rounded-md border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right ">
          <span className="block truncate">{selected.name}</span>
          <span className="pointer-events-none absolute inset-y-0 right-0 flex items-center pr-2">
            <DownArrowIcon className="h-4 w-4 text-slate-500" />
          </span>
        </Listbox.Button>
        <Listbox.Options className="absolute mt-1 max-h-60 w-full overflow-auto rounded-md bg-white shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none ">
          {values.map((target_group) => (
            <Listbox.Option key={target_group.id} value={target_group}>
              {({ active }) => (
                <div
                  className={`${
                    active ? "bg-slate-100 text-slate-600" : "text-black"
                  } relative cursor-default select-none py-2 px-3`}
                >
                  <span className="block truncate font-normal">
                    {target_group.name}
                  </span>
                </div>
              )}
            </Listbox.Option>
          ))}
        </Listbox.Options>
      </div>
    </Listbox>
  );
};

export const MultiselectUncontrolled = ({
  selectedValues,
  onChange,
  label_text,
  help_text,
  options,
  name,
}) => {
  const ref = useRef(null);
  return (
    <>
      <select className="hidden" ref={ref} />
      <Listbox
        value={selectedValues}
        multiple
        onChange={(newValue) => {
          console.log("Listbox onChange internal", newValue);
          onChange(newValue);
          if (ref.current) {
            ref.current.dispatchEvent(new Event("change", { bubbles: true }));
          }
        }}
        name={name}
        className="text-base"
      >
        <div className="relative">
          <Listbox.Label className="block text-sm font-medium text-gray-700">
            {label_text}
          </Listbox.Label>
          <Listbox.Button className="relative w-full cursor-pointer rounded-md border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right ">
            <span className="block truncate">
              {selectedValues
                .map((id) => options.find((option) => option.id === id)?.name)
                .join(", ") || help_text}
            </span>
            <span className="pointer-events-none absolute inset-y-0 right-0 flex items-center pr-2">
              <DownArrowIcon className="h-4 w-4 text-slate-500" />
            </span>
          </Listbox.Button>
          <Listbox.Options className="absolute z-10 mt-1 max-h-60 w-full overflow-auto rounded-md bg-white shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none ">
            {options.map((target_group) => (
              <Listbox.Option key={target_group.id} value={target_group.id}>
                {({ active, selected }) => (
                  <div
                    className={`${
                      active ? "bg-slate-100" : ""
                    } relative cursor-default select-none py-2 pl-10 pr-4`}
                  >
                    <span
                      className={`${
                        selected ? "font-medium" : "font-normal"
                      } block truncate`}
                    >
                      {target_group.name}
                    </span>
                    {selected ? (
                      <span className="absolute inset-y-0 left-0 flex items-center pl-3 text-slate-600">
                        <CheckIcon className="h-5 w-5" aria-hidden="true" />
                      </span>
                    ) : null}
                  </div>
                )}
              </Listbox.Option>
            ))}
          </Listbox.Options>
        </div>
      </Listbox>
    </>
  );
};
