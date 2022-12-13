const Section = ({ children, padding = true, border = false }) => {
  return (
    <div
      className={`${padding ? "px-8 py-8" : ""} ${
        border ? "border border-slate-500" : ""
      } w-full rounded-md bg-white shadow`}
    >
      {children}
    </div>
  )
}

export default Section
