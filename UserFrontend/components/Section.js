const Section = ({ children, padding }) => {
  return (
    <div
      className={`${
        padding ? "px-4 py-4" : ""
      } w-full rounded-md bg-white shadow`}
    >
      {children}
    </div>
  )
}

Section.defaultProps = {
  padding: true,
}

export default Section
