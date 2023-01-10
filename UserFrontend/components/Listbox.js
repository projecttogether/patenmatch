import { useController } from "react-hook-form"

import { Listbox as ListBox } from "@headlessui/react"

export const Listbox = (props) => {
  const {
    field: { value, onChange },
  } = useController(props)

  const { people } = props

  return (
    <>
      <ListBox value={value} onChange={onChange}>
        <ListBox.Button className="relative w-full cursor-pointer rounded-md  border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500 focus:ring-slate-500 rtl:text-right sm:text-base">
          {value ? value.name : "Select Person"}
        </ListBox.Button>
        <ListBox.Options>
          {people.map((person) => (
            <ListBox.Option
              key={person.id}
              value={person}
              disabled={person.unavailable}
            >
              {person.name}
            </ListBox.Option>
          ))}
        </ListBox.Options>
      </ListBox>
    </>
  )
}
