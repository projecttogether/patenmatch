const Section = ({
  children,
  padding = true,
  border = false,
  className = "",
}) => {
  return (
    <div
      className={`${padding ? "px-8 py-8" : ""} ${
        border ? "outline outline-1 outline-slate-300" : ""
      } ${className} w-full rounded-md bg-white shadow`}
    >
      {children}
    </div>
  )
}

export default Section
