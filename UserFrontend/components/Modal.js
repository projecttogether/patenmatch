import { Dialog, Transition } from "@headlessui/react"
import { Fragment, useState } from "react"
import { useTranslation } from "next-i18next"

import { Listbox } from "./Listbox"
import { useForm } from "react-hook-form"

import { XMarkIcon } from "@heroicons/react/24/outline"

export default function Modal({ title, text, callback = undefined, children }) {
  const { t } = useTranslation("common")

  let [isOpen, setIsOpen] = useState(true)

  function closeModal() {
    setIsOpen(false)
    callback()
  }

  function openModal() {
    setIsOpen(true)
  }
  return (
    <>
      <Transition appear show={isOpen} as={Fragment}>
        <Dialog as="div" className="relative z-10" onClose={closeModal}>
          <Transition.Child
            as={Fragment}
            enter="ease-out duration-300"
            enterFrom="opacity-0"
            enterTo="opacity-100"
            leave="ease-in duration-200"
            leaveFrom="opacity-100"
            leaveTo="opacity-0"
          >
            <div className="fixed inset-0 bg-black bg-opacity-25" />
          </Transition.Child>

          <div className="fixed inset-0 overflow-y-auto">
            <div className="flex min-h-full items-center justify-center p-4 text-center">
              <Transition.Child
                as={Fragment}
                enter="ease-out duration-300"
                enterFrom="opacity-0 scale-95"
                enterTo="opacity-100 scale-100"
                leave="ease-in duration-200"
                leaveFrom="opacity-100 scale-100"
                leaveTo="opacity-0 scale-95"
              >
                <Dialog.Panel className="relative w-full max-w-md transform overflow-hidden rounded-md bg-white p-6 text-left align-middle shadow-xl transition-all">
                  <div>
                    <div className="absolute top-0 right-0 hidden pt-4 pr-4 sm:block">
                      <button
                        type="button"
                        className="rounded-md bg-white text-gray-400 hover:text-gray-500 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2"
                        onClick={closeModal}
                      >
                        <span className="sr-only">Close</span>
                        <XMarkIcon className="h-6 w-6" aria-hidden="true" />
                      </button>
                    </div>
                    <Dialog.Title
                      as="h3"
                      className="text-lg font-medium leading-6 text-gray-900"
                    >
                      {title}
                    </Dialog.Title>
                  </div>
                  <div className="mt-2">
                    <p className="text-sm text-gray-500">{text}</p>
                  </div>
                  {children}
                </Dialog.Panel>
              </Transition.Child>
            </div>
          </div>
        </Dialog>
      </Transition>
    </>
  )
}

export const OrganizationContactModal = (props) => {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm()
  const onSubmit = (data) => console.log(data)

  return (
    <Modal {...props}>
      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="space-y-4 pt-4">
          <div>
            <div className="flex justify-between">
              <label
                htmlFor="email"
                className="block text-sm font-medium text-gray-700"
              >
                {/* {t("match_query.email")}* */}
                Email
              </label>
            </div>
            <input
              type="email"
              name="email"
              id="email"
              autoComplete="given-name"
              {...register("email", {
                required: { value: true, message: "An E-Mail is required" },
              })}
              className={`${
                errors.email
                  ? "border-red-500 focus:border-red-500 focus:ring-red-500"
                  : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
              } mt-1 block w-full rounded-md shadow-sm sm:text-sm`}
            />
            {errors.email && (
              <span className="mt-1 block text-sm text-red-700">
                {errors.email.message}
              </span>
            )}
          </div>
          <div>
            <label
              htmlFor="postal_address"
              className="block text-sm font-medium text-gray-700"
            >
              {/* {t("match_query.zip_code")} */} Zip
            </label>
            <input
              type="text"
              name="postal_address"
              id="postal_address"
              autoComplete="given-name"
              {...register("postal_address", {
                required: {
                  value: true,
                  message: "A Postal address is required",
                },
                pattern: {
                  value: /\d{5}/,
                  message: "A valid postal address is required (e.g. 10179)",
                },
              })}
              className={`${
                errors.postal_address
                  ? "border-red-500 focus:border-red-500 focus:ring-red-500"
                  : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
              } mt-1 block w-full rounded-md shadow-sm sm:text-sm`}
            />
            {errors.postal_address && (
              <span className="mt-1 block text-sm text-red-700">
                {errors.postal_address.message}
              </span>
            )}
          </div>

          <div className="pt-2">
            <p className="text-sm text-gray-500">
              Indem du hier auf abschicken klickst, wird ein sehr wichtiger
              Prozess angestoßen.
            </p>
            <div className="mt-4">
              <button
                type="submit"
                className="inline-flex justify-center rounded-md border border-transparent bg-slate-200 px-4 py-2 text-sm font-medium text-slate-900 hover:bg-slate-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-slate-500 focus-visible:ring-offset-2"
              >
                Submit
              </button>
            </div>
          </div>
        </div>
      </form>
    </Modal>
  )
}
