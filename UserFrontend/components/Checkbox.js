export const Checkbox = ({
  name,
  labelText,
  register,
  registerOptions,
  errors,
  className,
  ...props
}) => {
  return (
    <>
      <div className="relative flex items-start">
        <div className="flex h-5 items-center">
          <input
            id={name}
            name={name}
            type="checkbox"
            {...register(name, registerOptions)}
            className={`${
              errors[name]
                ? "border-red-300 focus:border-red-500 focus:outline-none focus:ring-red-500"
                : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
            } ${className} h-4 w-4 rounded-md text-slate-500 shadow-sm`}
          />
        </div>
        <label
          htmlFor={name}
          className="ml-3 block text-sm font-medium text-gray-700"
        >
          {labelText}
          {errors[name] && (
            <span className="block text-sm text-red-600">
              {errors[name].message}
            </span>
          )}
        </label>
      </div>
    </>
  )
}
