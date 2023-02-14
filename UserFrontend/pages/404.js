import { MenuLink } from "@/components/StaticI18nLink";
import { PatenmatchLogo } from "@/ui/logo";

const Page404 = () => {
  return (
    <main>
      <div className="flex h-screen w-screen items-center justify-center bg-slate-100">
        <PatenmatchLogo className="inline" />
        <p className="ml-3 inline">
          This page does not exist. Return to the{" "}
          <MenuLink href="/">
            <span className="cursor-pointer text-slate-700 underline underline-offset-2">
              patenmatch.de
            </span>
          </MenuLink>{" "}
          homepage.
        </p>
      </div>
    </main>
  );
};

export default Page404;
