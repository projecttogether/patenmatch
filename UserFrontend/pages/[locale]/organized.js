import Head from "next/head";

import { Navbar } from "@/components/Navbar";
import { Hero } from "@/components/Hero";
import { Explanation } from "@/components/Explanation";
import { Features } from "@/components/Features";
import { Process } from "@/components/Process";
import { Testimonial } from "@/components/Testimonial";
import { Footer } from "@/components/Footer";

export default function OrganizedPage() {
  return (
    <>
      <Head>
        <title>DeceptiConf - A community-driven design conference</title>
        <meta
          name="description"
          content="At DeceptiConf you’ll learn about the latest dark patterns being developed to trick even the smartest visitors, and you’ll learn how to deploy them without ever being detected."
        />
      </Head>
      <Navbar />
      <main>
        <Hero />
        <Explanation />
        <Features />
        <Process />
        <Testimonial />
      </main>
      <Footer />
    </>
  );
}
