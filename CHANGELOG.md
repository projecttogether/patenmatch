# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]
### Added
- (api) Add `/v1/organization/for_privacy_policy` endpoint to query the organizations for the privacy policy list

### Changed
- (admin-frontend) Update Angular to 15.0.1

### Removed
- (operation) Remove unused AWS SES email templates

## [1.2.1] - 2022-11-10
### Changed
- (api) Hotfix QA process not anonymizing as expected

## [1.2.0] - 2022-11-10
No changes compared to 1.2.0-rc3.

## [1.2.0-rc3] - 2022-11-08
### Changed
- (api) Fix AWS email service not being used for the staging API

## [1.2.0-rc2] - 2022-11-05
### Added
- (admin-frontend) Add missing languages to match query demo page
- (admin-frontend) Allow organizations with distance = 0km

### Changed
- (api) Expose `/v1/testing/template` endpoint to staging environment to test the templates

## [1.2.0-rc1] - 2022-11-03
### Added
- (api) Fallback to English if translation is not available in target language
- (api) Add delay to email sending to not exceed AWS thresholds
- (admin-frontend) Add "copy email to clipboard" functionality to QA match list
- (operation) Build docs automatically on version tag push
- (tools) Add tool to convert multilingual CSV files to i18next JSON
- (api) Add new languages: fr, ps, ru, tr

### Changed
- (api) Increase confirmation token lifetime to 5 days and QA token to 6 months
- (admin-frontend) Rename folder to `AdminFrontend` to avoid confusion with the `UserFrontend`
- (api) Use i18next translation backend instead of .NET resx

## [1.2.0-alpha4] - 2022-10-16
### Changed
- (api) Fix email template of QA request
- (admin-frontend) Add code to debug qa not-loading bug
- (operation) Fix staging env base url

## [1.2.0-alpha3] - 2022-10-14
### Added
- (api) Finish QA process
- (api) (admin-frontend) Implement non-contacted list

### Removed
- Remove support for MongoDB (it's not worth the maintenance costs anymore)

## [1.2.0-alpha2] - 2022-09-27
### Added
- (api) Add Persian target group translations
- (api) (admin-frontend) Organization can now be enabled/disabled (when disabled they are no longer part of the match process)
- (api) First part of QA process
- (admin-frontend) QA process can be launched via the admin frontend
- (api) Implement localization based upon .NET .resx files

### Changed
- (api) Update target group translations for UA, AR
- (api) Rename Ukranian language code from ua to uk to comply with ISO 639-1
- (api) Fix unhandled exception when an expired token is passed
- (api) Increase confirmation link (token) expiration to 72h (from 24h)

## [1.2.0-alpha1] - 2022-08-20
### Added
- (admin frontend) If the URL host contains `staging`, we also use the staging API url now
- (admin frontend) Add test frontend link to menu

### Changed
- (admin frontend) Add small bottom margin to organization list table
- (api) Architecture clean ups
- (api) Use app-internal template engine for emails instead of relying on AWS SES here. This also fixes a (non-critical) XSS vulnerability.

## [1.1.1] - 2022-08-17
### Changed
- Fix target group name in email incorrectly being a serialized JSON string instead of the actual name

## [1.1.0] - 2022-08-17
### Added
- Add target group and postal code to match result email
- Show API Version in admin frontened

### Changed
- Fix overflowing organization list in admin frontend
- Cosmetic style tweaks in the admin frontend (change page title, change primary color, replace logo)

### Removed
- Remove support for AWS DynamoDB
- Remove (currently unused) `geo_position` field from `/api/match_query` endpoint (this was necessary to guarantee a valid postal code in the email)

## [1.0.0] - 2022-07-23
First public release


[Unreleased]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.1...HEAD
[1.2.1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0...1.2.1
[1.2.0]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-rc3...1.2.0
[1.2.0-rc3]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-rc2...v1.2.0-rc3
[1.2.0-rc2]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-rc1...v1.2.0-rc2
[1.2.0-rc1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha4...v1.2.0-rc1
[1.2.0-alpha4]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha3...v1.2.0-alpha4
[1.2.0-alpha3]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha2...v1.2.0-alpha3
[1.2.0-alpha2]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha1...v1.2.0-alpha2
[1.2.0-alpha1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.1.1...v1.2.0-alpha1
[1.1.1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc12...v1.0.0
