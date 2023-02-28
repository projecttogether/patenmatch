import { SmallContainer } from "@/components/Container";
export const Hero = () => {
  return (
    <>
      <div className="relative pt-36 pb-20 sm:py-24">
        <div className="absolute inset-x-0 top-0 -bottom-14 overflow-hidden bg-slate-200">
          <div className="absolute inset-x-0 -top-4 h-40 bg-gradient-to-b from-white" />
          <div className="absolute inset-x-0 bottom-0 h-20 bg-gradient-to-t from-white" />
        </div>
        <SmallContainer className="relative">
          <div className="mx-auto max-w-2xl lg:max-w-4xl lg:px-12">
            <div className="hidden sm:mb-8 sm:flex sm:justify-center">
              <div className="relative rounded-full py-1 px-3 text-sm leading-6 text-gray-600 ring-1 ring-gray-300 hover:ring-white/20">
                Wie du deine Organisation registrieren kannst{" "}
                <a href="#" className="font-semibold text-gray-800">
                  <span className="absolute inset-0" aria-hidden="true" />
                  Mehr erfahren <span aria-hidden="true">&rarr;</span>
                </a>
              </div>
            </div>
            <div className="text-center">
              <h1 className="text-4xl font-bold tracking-tight text-slate-700 sm:text-6xl">
                Patenmatch Hero Title text
              </h1>
              <p className="mt-6 text-lg leading-6 text-gray-500 sm:text-xl sm:leading-8">
                Anim aute id magna aliqua ad ad non deserunt sunt. Qui irure qui
                lorem cupidatat commodo. Elit sunt amet fugiat veniam occaecat
                fugiat aliqua.
              </p>
              <div className="mt-10 flex flex-col items-center justify-center gap-y-3 sm:flex-row sm:gap-x-6 sm:gap-y-0">
                <a
                  href="#"
                  className="w-full rounded-md bg-slate-600 px-3.5 py-1.5 text-base font-semibold leading-7 text-white shadow-sm hover:bg-slate-500 sm:w-auto"
                >
                  Pat:in finden
                </a>
                <a
                  href="#"
                  className="w-full rounded-md bg-gray-300 px-3.5 py-1.5 text-base font-semibold leading-7 text-gray-900 shadow-sm hover:bg-gray-200 sm:w-auto"
                >
                  Pat:in werden
                </a>
              </div>
            </div>
          </div>
        </SmallContainer>
      </div>
    </>
  );
};
