const Section = ({ children, padding = true }) => {
  return (
    <div
      className={`${
        padding ? "px-8 py-8" : ""
      } w-full rounded-md bg-white shadow`}
    >
      {children}
    </div>
  )
}

export default Section
