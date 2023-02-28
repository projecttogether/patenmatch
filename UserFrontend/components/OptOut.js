import Script from "next/script";

export const OptOut = () => {
  return (
    <>
      <div id="matomo-opt-out"></div>
      <Script src="https://projecttogether.matomo.cloud/index.php?module=CoreAdminHome&action=optOutJS&divId=matomo-opt-out&language=de&fontColor=000000&fontSize=16px&fontFamily=Arial&showIntro=1" />
    </>
  );
};
