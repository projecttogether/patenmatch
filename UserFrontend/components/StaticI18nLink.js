import { forwardRef } from "react";

import Link from "next/link";
import { useRouter } from "next/router";

import { useTranslation } from "next-i18next";

// The StaticI18nLink works with Static Site Generation with `next export`.
export const StaticI18nLink = (props) => {
  const { i18n } = useTranslation();
  const router = useRouter();

  const locale = props.locale || i18n.language || "";

  if (!locale) {
    const href = props.href || router.asPath;
    return <Link {...props} href={href}></Link>;
  } else {
    const href = props.href
      ? `/${locale}${props.href}`
      : router.pathname.replace("[locale]", locale);
    return <Link {...props} href={href} locale={undefined}></Link>;
  }
};

StaticI18nLink.displayName = "StaticI18nLink";

// The MenuLink works like the StaticI18nLink but exposes the child <a> tag
// which is needed for the Language Menu to properly close on click.
export const MenuLink = forwardRef((props, ref) => {
  const { i18n } = useTranslation();
  const router = useRouter();

  let { href, children, ...rest } = props;

  const locale = props.locale || i18n.language || "";

  if (!locale) {
    const href = props.href || router.asPath;
    return (
      <Link {...props} href={href}>
        <a ref={ref} {...rest}>
          {children}
        </a>
      </Link>
    );
  } else {
    const href = props.href
      ? `/${locale}${props.href}`
      : router.pathname.replace("[locale]", locale);
    return (
      <Link {...props} href={href} locale={undefined}>
        <a ref={ref} {...rest}>
          {children}
        </a>
      </Link>
    );
  }
});

MenuLink.displayName = "MenuLink";
