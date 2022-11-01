import { StaticI18nLink } from "../components/StaticI18nLink"
import { useState } from "react"
import { Listbox } from "@headlessui/react"

const ContactForm = ({ targetGroups }) => {
  const [formData, setFormData] = useState({
    firstname: "",
    lastname: "",
    email: "",
    postalcode: "",
    targetGroup: targetGroups[0].id,
    //targetGroup: 0,
    acceptPrivacyPolicy: false,
  })

  const handleInput = (event) => {
    const fieldName = event.target.name
    const fieldValue = event.target.value

    setFormData((prevState) => ({
      ...prevState,
      [fieldName]: fieldValue,
    }))
  }

  const handleSubmit = async (event) => {
    // Stop the form from submitting and refreshing the page.
    event.preventDefault()

    // Get data from the form.
    const data = formData

    // Send the data to the server in JSON format.
    const JSONdata = JSON.stringify(data)

    const API_URL = "https://api.staging.patenmatch.de"
    const REDIRECT_URL = window.location.href

    // API endpoint where we send form data.
    const endpoint = `${API_URL}/v1/match_query?redirect_url=${REDIRECT_URL}`

    // Form the request for sending data to the server.
    const options = {
      // The method is POST because we are sending data.
      method: "POST",
      // Tell the server we're sending JSON.
      headers: {
        Accept: "application/json",
        "Content-Type": "application/json",
      },
      // Body of the request is the JSON data we created above.
      body: JSONdata,
    }

    // Send the form data to our forms API on Vercel and get a response.
    const response = await fetch(endpoint, options)

    // Get the response data from server as JSON.
    // If server returns the name submitted, that means the form works.
    const result = await response.json()
    console.log(`JSON Data ${JSONdata}`)
    console.log(`Result ${result}`)
  }

  const DownArrowIcon = () => (
    <svg
      xmlns="http://www.w3.org/2000/svg"
      fill="none"
      viewBox="0 0 24 24"
      strokeWidth="2.5"
      stroke="currentColor"
      className="h-4 text-slate-500"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M19.5 8.25l-7.5 7.5-7.5-7.5"
      />
    </svg>
  )

  return (
    <div className="w-full">
      <form onSubmit={handleSubmit}>
        <div className="grid grid-cols-4 gap-6">
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="firstname"
              className="block text-sm font-medium text-gray-700"
            >
              Vorname
            </label>
            <input
              type="text"
              name="firstname"
              id="firstname"
              autoComplete="given-name"
              onChange={handleInput}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="lastname"
              className="block text-sm font-medium text-gray-700"
            >
              Nachname
            </label>
            <input
              type="text"
              name="lastname"
              id="lastname"
              autoComplete="given-name"
              onChange={handleInput}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="email"
              className="block text-sm font-medium text-gray-700"
            >
              E-Mail
            </label>
            <input
              type="text"
              name="email"
              id="email"
              autoComplete="given-name"
              onChange={handleInput}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="postalcode"
              className="block text-sm font-medium text-gray-700"
            >
              Postleitzahl
            </label>
            <input
              type="text"
              name="postalcode"
              id="postalcode"
              pattern="[0-9]{0,5}"
              autoComplete="given-name"
              onChange={handleInput}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-slate-500 focus:ring-slate-500 sm:text-sm"
            />
          </div>
          <div className="col-span-4 md:col-span-2">
            <label
              htmlFor="targetGroup"
              className="block text-sm font-medium text-gray-700"
            >
              Für wen suchst Du einen Paten oder eine Patin?
            </label>

            <Listbox
              name="targetGroup"
              id="targetGroup"
              value={formData.targetGroup}
              onChange={(e) => setFormData({ ...formData, targetGroup: e })}
            >
              <div className="relative mt-1">
                <Listbox.Button className="relative w-full cursor-pointer rounded-md  border border-gray-300 bg-white py-2 pl-3 pr-10 text-left focus:border-slate-500  focus:ring-slate-500 sm:text-sm">
                  <span className="block truncate">
                    {targetGroups
                      .filter(
                        (targetGroup) => targetGroup.id == formData.targetGroup,
                      )
                      .map((targetGroup) => (
                        <span key={targetGroup.id}>{targetGroup.name}</span>
                      ))}
                  </span>
                  <span className="pointer-events-none absolute inset-y-0 right-0 flex items-center pr-2">
                    <DownArrowIcon />
                  </span>
                </Listbox.Button>

                <Listbox.Options className="absolute mt-1 max-h-60 w-full overflow-auto rounded-md bg-white  text-base shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none sm:text-sm">
                  {targetGroups.map((targetGroup) => (
                    <Listbox.Option
                      key={targetGroup.id}
                      className={({ active }) =>
                        `relative cursor-default select-none px-3 py-2 ${
                          active ? "bg-slate-100 text-slate-600" : "text-black"
                        }`
                      }
                      value={targetGroup.id}
                    >
                      {targetGroup.name}
                    </Listbox.Option>
                  ))}
                </Listbox.Options>
              </div>
            </Listbox>
            <div className="inline pt-2 text-sm text-gray-500">
              {targetGroups
                .filter((targetGroup) => targetGroup.id == formData.targetGroup)
                .map((targetGroup) => (
                  <span key={targetGroup.id}>{targetGroup.description}</span>
                ))}
            </div>
          </div>
          <fieldset className="col-span-4 md:col-span-2">
            <div className="mt-4 space-y-4">
              <div className="flex items-start">
                <div className="flex h-5 items-center">
                  <input
                    id="acceptPrivacyPolicy"
                    name="acceptPrivacyPolicy"
                    type="checkbox"
                    onChange={handleInput}
                    className="h-4 w-4 cursor-pointer rounded border-gray-300 text-slate-600 focus:ring-slate-500"
                  />
                </div>
                <div className="text-sm ltr:ml-3 rtl:mr-3">
                  <label
                    htmlFor="acceptPrivacyPolicy"
                    className="font-medium text-gray-700"
                  >
                    Hiermit stimme ich der{" "}
                    <StaticI18nLink href="/datenschutz">
                      <span className="cursor-pointer underline">
                        Datenschutzerklärung
                      </span>
                    </StaticI18nLink>{" "}
                    zu und bin damit einverstanden, dass die von mir
                    eingegebenen Daten verarbeitet und an Dritte
                    (Patenschaftsorganisationen) weitergeleitet werden.
                  </label>
                </div>
              </div>
            </div>
          </fieldset>
        </div>
        <div className="py-3 text-center sm:text-right">
          <button
            type="submit"
            className="inline-flex w-full justify-center rounded-md bg-slate-600 py-2 px-12 text-sm font-medium text-white hover:bg-slate-700 focus:outline-none focus:ring-2 focus:ring-slate-500 focus:ring-offset-2 md:w-6"
          >
            Absenden
          </button>
        </div>
      </form>
    </div>
  )
}

export default ContactForm
