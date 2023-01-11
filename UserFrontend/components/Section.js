const Section = ({
  children,
  padding = true,
  border = false,
  className = "",
  onClick = undefined,
  ...props
}) => {
  return (
    <div
      onClick={onClick}
      className={`${padding ? "px-8 py-8" : ""} ${
        border ? "outline outline-1 outline-slate-300" : ""
      } ${className} w-full rounded-md bg-white shadow`}
      {...props}
    >
      {children}
    </div>
  )
}

export default Section
