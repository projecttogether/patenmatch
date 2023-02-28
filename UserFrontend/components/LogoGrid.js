import Image from "next/image";

export const LogoGrid = ({ logoPaths }) => {
  return (
    <div className="grid grid-cols-12 items-center gap-8 py-3 sm:gap-10">
      {logoPaths.map((logoPath, index) => {
        return (
          <div key={index} className="col-span-10 sm:col-span-6 md:col-span-4">
            <div className="mx-auto w-1/2 sm:w-5/6">
              <Image
                src={logoPath}
                alt="Patenmatch Logo"
                layout="responsive"
                unoptimized
              />
            </div>
          </div>
        );
      })}
    </div>
  );
};
