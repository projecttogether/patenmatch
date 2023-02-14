export const Input = ({
  name,
  labelText,
  type = "text",
  register,
  registerOptions,
  errors,
  className,
  ...props
}) => {
  return (
    <div>
      <label htmlFor={name} className="block text-sm font-medium text-gray-700">
        {labelText}
      </label>
      <input
        type={type}
        name={name}
        id={name}
        autoComplete="given-name"
        {...register(name, registerOptions)}
        className={`${
          errors[name]
            ? "border-red-300 focus:border-red-500 focus:outline-none focus:ring-red-500"
            : "border-gray-300 focus:border-slate-500 focus:ring-slate-500"
        } ${className} rounded-md shadow-sm`}
      />
      {errors[name] && (
        <span className="mt-2 block text-sm text-red-600">
          {errors[name].message}
        </span>
      )}
    </div>
  )
}
