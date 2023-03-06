import Image from "next/image";

import { SmallContainer } from "@/components/Container";
import backgroundImage from "@/public/3.webp";

export const Testimonial = () => {
  return (
    <section
      id="testimonial"
      aria-label="Testimonial"
      className="py-10 sm:py-16"
    >
      <div className="relative overflow-hidden bg-gray-900 px-6 py-12 shadow-xl sm:mx-auto sm:max-w-5xl sm:rounded-lg sm:py-24 sm:px-10 md:px-12 lg:px-20">
        <Image
          className="absolute inset-0 h-full w-full object-cover"
          src={backgroundImage}
          alt="asdf"
          unoptimized
        />
        <div className="absolute inset-0 bg-slate-500/80 mix-blend-multiply" />
        <div className="relative mx-auto max-w-2xl lg:mx-0">
          <figure>
            <blockquote className="text-lg font-semibold text-white sm:text-xl sm:leading-8">
              <p>
                “Patenmatch.de ist ein nützlicher zusätzlicher Kanal, über den
                Geflüchtete Gesuche an uns senden können. Die Plattform macht es
                uns leicht, Kontakt mit Geflüchteten, die in unserer Stadt eine
                Pat:innenschaft suchen, aufzunehmen.”
              </p>
            </blockquote>
            <figcaption className="mt-6 text-base text-white">
              <div className="font-semibold">Willma Freiwilligenagentur</div>
              <div className="mt-1">Friedrichshain-Kreuzberg</div>
            </figcaption>
          </figure>
        </div>
      </div>
    </section>
  );
};
