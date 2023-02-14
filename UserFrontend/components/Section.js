export const Section = ({
  padding = true,
  className = "",
  children,
  ...props
}) => {
  return (
    <div
      className={`${
        padding ? "px-8 py-8" : ""
      } ${className} w-full rounded-md bg-white shadow`}
      {...props}
    >
      {children}
    </div>
  )
}
