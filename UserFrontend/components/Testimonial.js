import { SmallContainer } from "@/components/Container";

export const Testimonial = () => {
  return (
    <section
      id="testimonial"
      aria-label="Testimonial"
      className="py-10 sm:py-16"
    >
      <SmallContainer>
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
                  “Lorem ipsum dolor sit amet consectetur adipisicing elit. Nemo
                  expedita voluptas culpa sapiente alias molestiae. Numquam
                  corrupti in laborum sed rerum et corporis.”
                </p>
              </blockquote>
              <figcaption className="mt-6 text-base text-white">
                <div className="font-semibold">Judith Black</div>
                <div className="mt-1">CEO of Workcation</div>
              </figcaption>
            </figure>
          </div>
        </div>
      </SmallContainer>
    </section>
  );
};
