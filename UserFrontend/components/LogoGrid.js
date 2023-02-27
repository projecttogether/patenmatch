export const LogoGrid = ({ logoPaths }) => {
  return (
    <div className="grid grid-cols-12 items-center gap-8 py-3 sm:gap-10">
      {logoPaths.map((logoPath, index) => {
        return (
          <div key={index} className="col-span-10 sm:col-span-6 md:col-span-4">
            <div className="mx-auto w-1/2 sm:w-5/6">
              <img src={logoPath} alt="Patenmatch Logo" layout="responsive" />
            </div>
          </div>
        );
      })}
    </div>
  );
};

export const NewLogoGrid = ({ logoPaths, className }) => {
  return (
    <div
      className={`-mx-6 grid grid-cols-2 gap-1 overflow-hidden bg-slate-200 px-1 py-1 sm:mx-0 md:grid-cols-6 ${className}`}
    >
      {logoPaths.map((logoPath, index) => {
        return (
          <div key={index} className="group flex bg-white p-8 sm:p-10">
            <img
              src={logoPath}
              alt="Patenmatch Logo"
              className="max-h-10 w-full scale-100 object-contain transition duration-300 ease-in-out group-hover:scale-110"
              layout="responsive"
            />
          </div>
        );
      })}
    </div>
  );
};
