import { useTranslation } from "next-i18next";
import { serverSideTranslations } from "next-i18next/serverSideTranslations";

import { ContainerTest, SmallContainer } from "@/components/Container";
import { LogoGrid } from "@/components/LogoGrid";
import { Steps } from "@/components/Steps";
import { getI18nPaths } from "@/getI18nPaths";
import i18nextConfig from "@/next-i18next.config";
import { CheckIcon, MapPinIcon, TargetGroupIcon } from "@/ui/icon";
import Image from "next/image";
import backgroundImage from "@/public/background.jpg";

const Test = () => {
  const { t, i18n } = useTranslation("common");

  const tiers = [
    {
      name: "Pat:in finden",
      id: "tier-hobby",
      href: "#",
      description:
        "Modi dolorem expedita deleniti. Corporis iste qui inventore pariatur adipisci vitae.",
      features: [
        "Unterstützung bei dem Start in Deutschland",
        "Betreuung und Austausch zu unterschiedlichen Themen (z.B. Sport, Kultur, Freizeit, Behördenbegleitung, etc.)",
        "Förderung der Sprachkenntnisse",
        "Neue Kontakte und Freundschaften",
      ],
    },
    {
      name: "Pat:in werden",
      id: "tier-team",
      href: "#",
      description:
        "Explicabo quo fugit vel facere ullam corrupti non dolores. Expedita eius sit sequi.",
      features: [
        "Kultureller Austausch und Erweiterung des eigenen Horizonts",
        "Eigenbeitrag für mehr Teilhabe in deiner Stadt",
        "Neue Bekanntschaften und Freundschaften",
      ],
    },
  ];

  return (
    <main dir={i18n.dir(i18n.language)}>
      <ContainerTest>
        {/* HERO SECTION */}
        <div className="relative isolate mt-5 overflow-hidden rounded-lg bg-gray-900">
          <img
            src="https://images.unsplash.com/photo-1502444330042-d1a1ddf9bb5b?ixlib=rb-4.0.3&ixid=MnwxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8&auto=format&fit=crop&w=2830&q=80&blend=1E293B&sat=-100&exp=15&blend-mode=multiply"
            alt=""
            x
            className="absolute inset-0 -z-10 h-full w-full object-cover"
          />
          <div className="absolute inset-x-0 top-[-10rem] -z-10 transform-gpu overflow-hidden blur-3xl sm:top-[-20rem]">
            <svg
              className="relative left-[calc(50%-11rem)] -z-10 h-[21.1875rem] max-w-none -translate-x-1/2 rotate-[30deg] sm:left-[calc(50%-30rem)] sm:h-[42.375rem]"
              viewBox="0 0 1155 678"
            >
              <path
                fill="url(#45de2b6b-92d5-4d68-a6a0-9b9b2abad533)"
                fillOpacity=".2"
                d="M317.219 518.975L203.852 678 0 438.341l317.219 80.634 204.172-286.402c1.307 132.337 45.083 346.658 209.733 145.248C936.936 126.058 882.053-94.234 1031.02 41.331c119.18 108.451 130.68 295.337 121.53 375.223L855 299l21.173 362.054-558.954-142.079z"
              />
              <defs>
                <linearGradient
                  id="45de2b6b-92d5-4d68-a6a0-9b9b2abad533"
                  x1="1155.49"
                  x2="-78.208"
                  y1=".177"
                  y2="474.645"
                  gradientUnits="userSpaceOnUse"
                >
                  <stop stopColor="#9089FC" />
                  <stop offset={1} stopColor="#FF80B5" />
                </linearGradient>
              </defs>
            </svg>
          </div>
          <div className="px-6 lg:px-8">
            <div className="mx-auto max-w-2xl py-32 sm:py-48 lg:py-56">
              <div className="hidden sm:mb-8 sm:flex sm:justify-center">
                <div className="relative rounded-full py-1 px-3 text-sm leading-6 text-gray-400 ring-1 ring-white/10 hover:ring-white/20">
                  Wie du deine Organisation registrieren kannst{" "}
                  <a href="#" className="font-semibold text-white">
                    <span className="absolute inset-0" aria-hidden="true" />
                    Mehr erfahren <span aria-hidden="true">&rarr;</span>
                  </a>
                </div>
              </div>
              <div className="text-center">
                <h1 className="text-4xl font-bold tracking-tight text-white sm:text-6xl">
                  Patenmatch Hero Title text
                </h1>
                <p className="mt-6 text-lg leading-8 text-gray-300">
                  Anim aute id magna aliqua ad ad non deserunt sunt. Qui irure
                  qui lorem cupidatat commodo. Elit sunt amet fugiat veniam
                  occaecat fugiat aliqua.
                </p>
                <div className="mt-10 flex items-center justify-center gap-x-6">
                  <a
                    href="#"
                    className="rounded-md bg-slate-600 px-3.5 py-1.5 text-base font-semibold leading-7 text-white shadow-sm hover:bg-slate-500"
                  >
                    Pat:in finden
                  </a>
                  <a
                    href="#"
                    className="rounded-md bg-gray-300 px-3.5 py-1.5 text-base font-semibold leading-7 text-gray-900 shadow-sm hover:bg-gray-200"
                  >
                    Pat:in werden
                  </a>
                </div>
              </div>
            </div>
          </div>
          <div className="absolute inset-x-0 top-[calc(100%-13rem)] -z-10 transform-gpu overflow-hidden blur-3xl sm:top-[calc(100%-30rem)]">
            <svg
              className="relative left-[calc(50%+3rem)] h-[21.1875rem] max-w-none -translate-x-1/2 sm:left-[calc(50%+36rem)] sm:h-[42.375rem]"
              viewBox="0 0 1155 678"
            >
              <path
                fill="url(#ecb5b0c9-546c-4772-8c71-4d3f06d544bc)"
                fillOpacity=".2"
                d="M317.219 518.975L203.852 678 0 438.341l317.219 80.634 204.172-286.402c1.307 132.337 45.083 346.658 209.733 145.248C936.936 126.058 882.053-94.234 1031.02 41.331c119.18 108.451 130.68 295.337 121.53 375.223L855 299l21.173 362.054-558.954-142.079z"
              />
              <defs>
                <linearGradient
                  id="ecb5b0c9-546c-4772-8c71-4d3f06d544bc"
                  x1="1155.49"
                  x2="-78.208"
                  y1=".177"
                  y2="474.645"
                  gradientUnits="userSpaceOnUse"
                >
                  <stop stopColor="#9089FC" />
                  <stop offset={1} stopColor="#FF80B5" />
                </linearGradient>
              </defs>
            </svg>
          </div>
        </div>

        <div className="mx-auto mt-8 py-24 px-6 text-center lg:px-8">
          <h2 className="text-lg font-semibold leading-8 text-slate-900">
            Trusted by the world’s most innovative teams
          </h2>
          {/* <LogoGrid
            logoPaths={[
              "/orgs/1.webp",
              "/orgs/2.webp",
              "/orgs/3.webp",
              "/orgs/4.webp",
              "/orgs/5.webp",
              "/orgs/6.webp",
            ]}
            className="mx-24 mt-6"
          /> */}
        </div>
        {/* EXPLANATION SECTION */}
        <div className="rounded-lg bg-sky-700 py-12">
          <div className="mx-auto max-w-7xl px-6 lg:px-8">
            <div className="mx-auto grid max-w-2xl grid-cols-1 gap-y-12 gap-x-8 lg:mx-0 lg:max-w-none lg:grid-cols-12 lg:gap-y-16">
              <div className="lg:col-span-7 lg:ml-auto lg:pt-4 lg:pl-4">
                <h2 className="mt-2 text-3xl font-bold tracking-tight text-white sm:text-4xl">
                  A better workflow
                </h2>
                <p className="mt-6 text-lg leading-8 text-gray-100">
                  Sich in einem neuen Land zurechtzufinden, ist oft mit einigen
                  Herausforderungen verbunden. Der Neuanfang ist mit vielen
                  offenen Fragen verbunden und kann einen schnell überfordern.
                  Oft wünscht man sich eine Ansprechperson, die einen auf
                  menschlicher Ebene abholt und bei den ersten Schritten
                  begleitet. Eine Patenschaft kann als wirksame Lösung dienen,
                  um Neuankömmlinge bei der Orientierung zu unterstützen.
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
                <h2 className="mt-2 text-3xl font-bold tracking-tight text-white sm:text-4xl">
                  Was ist eine Patenschaft?
                </h2>
                <p className="mt-6 text-lg leading-8 text-gray-100">
                  Patenschaftsprogramme verbinden kürzlich in Deutschland
                  angekommene Geflüchtete mit Menschen, die über Ortskenntnis
                  verfügen und schon länger in Deutschland wohnen. Eine
                  Patenschaft fördert den interkulturellen Austausch und schafft
                  neue Begegnungen. Das hilft den Menschen, einen guten Start zu
                  haben und steigert das Wohlbefinden.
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
          </div>
        </div>
        {/* FEATURES SECTION */}

        <div className="mt-24 rounded-lg bg-slate-800 px-6 pb-24 pt-24 text-center text-slate-200 sm:pt-32 lg:px-8">
          <div className="mx-auto max-w-4xl">
            <p className="mt-2 text-4xl font-bold tracking-tight sm:text-5xl">
              The right price for you,{" "}
              <br className="hidden sm:inline lg:hidden" />
              whoever you are
            </p>
          </div>
          <div className="relative mt-6">
            <p className="mx-auto max-w-2xl text-lg leading-8">
              Lorem ipsum dolor sit, amet consectetur adipisicing elit. Velit
              numquam eligendi quos odit doloribus molestiae voluptatum.
            </p>
          </div>
          <div className="mt-16 px-6 lg:px-8">
            <div className="mx-auto grid max-w-md grid-cols-1 gap-8 lg:max-w-4xl lg:grid-cols-2">
              {tiers.map((tier) => (
                <div
                  key={tier.id}
                  className="flex flex-col justify-between rounded-3xl bg-white p-8 shadow-xl ring-1 ring-gray-900/10 sm:p-10"
                >
                  <div>
                    <h3
                      id={tier.id}
                      className="text-3xl font-bold leading-7 tracking-tight text-slate-600"
                    >
                      {tier.name}
                    </h3>
                    <p className="mt-6 text-base leading-7 text-gray-600">
                      {tier.description}
                    </p>
                    <ul
                      role="list"
                      className="mt-10 space-y-4 text-left text-sm leading-6 text-gray-600"
                    >
                      {tier.features.map((feature) => (
                        <li key={feature} className="flex gap-x-3">
                          <CheckIcon
                            className="h-6 w-5 flex-none text-slate-600"
                            aria-hidden="true"
                          />
                          {feature}
                        </li>
                      ))}
                    </ul>
                  </div>
                  <a
                    href={tier.href}
                    aria-describedby={tier.id}
                    className="mt-8 block rounded-md bg-slate-600 px-3.5 py-2 text-center text-sm font-semibold leading-6 text-white shadow-sm hover:bg-slate-500 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-600"
                  >
                    Get started today
                  </a>
                </div>
              ))}
            </div>
          </div>
        </div>

        <div className="lg:py-8">
          <div className="mx-auto flex max-w-7xl flex-col items-center justify-between space-y-8 px-6 lg:flex-row lg:space-y-0 lg:space-x-36">
            <div>
              <h1 className="text-4xl font-bold tracking-tight sm:mt-10 sm:text-6xl">
                Data to enrich your online business
              </h1>
              <p className="mt-6 text-lg leading-8">
                Ea non deserunt fugiat. Aliqua velit et in dolore et quis ex
                esse. In fugiat est laborum labore commodo proident esse minim
                nostrud labore. Minim labore excepteur velit sunt. Reprehenderit
                incididunt elit ullamco. Nisi proident in non adipisicing sint
                et amet ad consectetur. Mollit do laboris minim deserunt. Aliqua
                irure velit anim sint magna laborum reprehenderit sint esse
                dolor nulla eu duis ad. Ea non deserunt fugiat. Aliqua velit et
                in dolore et quis ex esse. In fugiat est laborum labore commodo
                proident esse minim nostrud labore. Minim labore excepteur velit
                sunt. Reprehenderit incididunt elit ullamco. Nisi proident in
                non adipisicing sint et amet ad consectetur. Mollit do laboris
                minim deserunt. Aliqua irure velit anim sint magna laborum
                reprehenderit sint esse dolor nulla eu duis ad.
              </p>
            </div>
            <Steps />
          </div>
        </div>

        {/* TESTIMONIAL SECTION */}
        <div className="mx-auto max-w-7xl py-8">
          <div className="relative overflow-hidden bg-gray-900 px-6 shadow-xl sm:rounded-lg sm:py-24 sm:px-10 md:px-12 lg:px-20">
            <img
              className="absolute inset-0 h-full w-full object-cover brightness-150 saturate-0"
              src="https://images.unsplash.com/photo-1559225306-3f60aa7b39a3?ixlib=rb-4.0.3&ixid=MnwxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8&auto=format&fit=crop&w=1548&q=80"
              alt=""
            />
            <div className="absolute inset-0 bg-slate-500/80 mix-blend-multiply" />
            <div className="relative mx-auto max-w-2xl lg:mx-0">
              <img
                className="h-12 w-auto"
                src="https://tailwindui.com/img/logos/workcation-logo-white.svg"
                alt=""
              />
              <figure>
                <blockquote className="mt-6 text-lg font-semibold text-white sm:text-xl sm:leading-8">
                  <p>
                    “Lorem ipsum dolor sit amet consectetur adipisicing elit.
                    Nemo expedita voluptas culpa sapiente alias molestiae.
                    Numquam corrupti in laborum sed rerum et corporis.”
                  </p>
                </blockquote>
                <figcaption className="mt-6 text-base text-white">
                  <div className="font-semibold">Judith Black</div>
                  <div className="mt-1">CEO of Workcation</div>
                </figcaption>
              </figure>
            </div>
          </div>
        </div>

        <div className="h-48" />
      </ContainerTest>
      <section id="schedule" aria-label="Schedule" className="py-20 sm:py-32">
        <SmallContainer className="relative z-10">
          <div className="mx-auto max-w-2xl lg:mx-0 lg:max-w-4xl lg:pr-24">
            <h2 className="font-display text-4xl font-medium tracking-tighter text-blue-600 sm:text-5xl">
              Our three day schedule is jam-packed with brilliant, creative,
              evil geniuses.
            </h2>
            <p className="font-display mt-4 text-2xl tracking-tight text-blue-900">
              The worst people in our industry giving the best talks you’ve ever
              seen. Nothing will be recorded and every attendee has to sign an
              NDA to watch the talks.
            </p>
          </div>
        </SmallContainer>
        <div className="relative mt-14 sm:mt-24">
          <div className="absolute inset-x-0 -top-40 -bottom-32 overflow-hidden bg-indigo-50">
            <Image
              className="absolute left-full top-0 -translate-x-1/2 sm:left-1/2 sm:translate-y-[-15%] sm:translate-x-[-20%] md:translate-x-0 lg:translate-x-[5%] lg:translate-y-[4%] xl:translate-y-[-8%] xl:translate-x-[27%]"
              src={backgroundImage}
              alt=""
              width={918}
              height={1495}
              unoptimized
            />
            <div className="absolute inset-x-0 top-0 h-40 bg-gradient-to-b from-white" />
            <div className="absolute inset-x-0 bottom-0 h-40 bg-gradient-to-t from-white" />
          </div>
          <SmallContainer className="relative">
            <div className="w-full">Test</div>
          </SmallContainer>
        </div>
      </section>
    </main>
  );
};

export const getStaticPaths = () => ({
  fallback: false,
  paths: getI18nPaths(),
});

export async function getStaticProps(ctx) {
  return {
    props: {
      ...(await serverSideTranslations(
        ctx?.params?.locale,
        ["common"],
        i18nextConfig,
      )),
    },
  };
}

export default Test;
