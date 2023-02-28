import { SmallContainer } from "@/components/Container";

export const Explanation = () => {
  return (
    <section
      id="explanation"
      aria-label="Explanation"
      className="py-10 sm:py-16"
    >
      <SmallContainer>
        <div className="mx-auto grid max-w-2xl grid-cols-1 gap-y-12 gap-x-8 lg:mx-0 lg:max-w-none lg:grid-cols-12 lg:gap-y-16">
          <div className="lg:col-span-7 lg:ml-auto lg:pt-4 lg:pl-4">
            <h2 className="mt-2 text-3xl font-bold tracking-tight sm:text-4xl">
              A better workflow
            </h2>
            <p className="mt-6 text-lg leading-8">
              Sich in einem neuen Land zurechtzufinden, ist oft mit einigen
              Herausforderungen verbunden. Der Neuanfang ist mit vielen offenen
              Fragen verbunden und kann einen schnell überfordern. Oft wünscht
              man sich eine Ansprechperson, die einen auf menschlicher Ebene
              abholt und bei den ersten Schritten begleitet. Eine Patenschaft
              kann als wirksame Lösung dienen, um Neuankömmlinge bei der
              Orientierung zu unterstützen.
            </p>
          </div>
          <div className="flex items-center justify-center lg:order-first lg:col-span-5 lg:justify-start">
            <img
              src="https://images.unsplash.com/photo-1677061856903-f8c1f20c5ff0?ixlib=rb-4.0.3&ixid=MnwxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8&auto=format&fit=crop&w=1770&q=80"
              alt="Product screenshot"
              className="h-full w-[24rem] rounded-lg object-cover shadow-lg lg:w-full"
              width={2432}
              height={1442}
            />
          </div>
          <div className="lg:col-span-7 lg:ml-auto lg:pt-4 lg:pl-4">
            <h2 className="mt-2 text-3xl font-bold tracking-tight sm:text-4xl">
              Was ist eine Patenschaft?
            </h2>
            <p className="mt-6 text-lg leading-8">
              Patenschaftsprogramme verbinden kürzlich in Deutschland
              angekommene Geflüchtete mit Menschen, die über Ortskenntnis
              verfügen und schon länger in Deutschland wohnen. Eine Patenschaft
              fördert den interkulturellen Austausch und schafft neue
              Begegnungen. Das hilft den Menschen, einen guten Start zu haben
              und steigert das Wohlbefinden.
            </p>
          </div>
          <div className="flex items-center justify-center lg:col-span-5 lg:justify-end">
            <img
              src="https://images.unsplash.com/photo-1677061856903-f8c1f20c5ff0?ixlib=rb-4.0.3&ixid=MnwxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8&auto=format&fit=crop&w=1770&q=80"
              alt="Product screenshot"
              className="h-full w-[24rem] rounded-lg object-cover shadow-lg lg:w-full"
              width={2432}
              height={1442}
            />
          </div>
        </div>
      </SmallContainer>
    </section>
  );
};
