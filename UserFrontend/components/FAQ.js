import { Disclosure, Transition } from "@headlessui/react"

export const Faq = ({ faq_list }) => {
  return (
    <div>
      {Object.entries(faq_list).map(([question, answer_parts], index) => {
        return (
          <Disclosure key={index} as="div" className="mt-2 first:mt-0">
            {({ open }) => (
              <>
                <Disclosure.Button className="flex w-full justify-between rounded-lg bg-slate-100 px-4 py-4 text-left text-base font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring focus-visible:ring-slate-500 focus-visible:ring-opacity-75">
                  <span>{question}</span>
                  <svg
                    xmlns="http://www.w3.org/2000/svg"
                    fill="none"
                    viewBox="0 0 24 24"
                    strokeWidth="2.5"
                    stroke="currentColor"
                    className={`${
                      open ? "rotate-180 transform" : "rotate-0"
                    } "h-4 text-slate-700"  w-4`}
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      d="M19.5 8.25l-7.5 7.5-7.5-7.5"
                    />
                  </svg>
                </Disclosure.Button>
                <Transition
                  show={open}
                  enter="transition duration-30 ease-out"
                  enterFrom="transform scale-100 opacity-0"
                  enterTo="transform scale-100 opacity-100"
                  leave="transition duration-30 ease-out"
                  leaveFrom="transform scale-100 opacity-100"
                  leaveTo="transform scale-100 opacity-0"
                >
                  <Disclosure.Panel
                    className="px-4 pt-4 pb-2 text-base text-gray-500"
                    static
                  >
                    {answer_parts.map((answer_part, j) => (
                      <p className="mb-2" key={j}>
                        {answer_part}
                      </p>
                    ))}
                  </Disclosure.Panel>
                </Transition>
              </>
            )}
          </Disclosure>
        )
      })}
    </div>
  )
}
