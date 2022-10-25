# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]
### Added
- (api) Fallback to English if translation is not available in target language

### Changed
- (api) Increase confirmation token lifetime to 5 days and QA token to 6 months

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
### Changed
- Configure API key via Terraform variables and change it
- Update version to 1.0.0 release version

## [1.0.0-rc12] - 2022-07-23
### Added
- Add language field to `MatchStat` model (derived from the match query)

### Changed
- Fix incorrect email template being used for Arabic translations

## [1.0.0-rc11] - 2022-07-23
### Added
- WAF rule to limit requests to 100/5 minutes
- Add Arabic language translations
- Emails are no longer sent to organizations twice when clicking the confirm link multiple times
- Add form language to match result email template

## [1.0.0-rc10] - 2022-07-22
### Added
- Add more target groups "adulescent" and "student"

### Changed
- Update email templates
- Update target group translations
- Rename staging to prod deployment and use higher hardware specs

## [1.0.0-rc9] - 2022-07-21
### Added
- Add Ukranian language support for to `/v1/target_group` (language code: `ua`)
- Add target group description text to make-match-query.html example based upon the test frontend
- Add support for a PostgreSQL backend
- Add required `accept_privacy_policy` flag to `/v1/match_query` endpoint

### Changed
- Fix missing JWT secret in development config

## [1.0.0-rc8] - 2022-07-20
### Changed
- Fix MongoDB cert authentication
- Make MongoContext an IoC singleton so it isn't re-created on each request
- Remove hardcoded JWT secret

## [1.0.0-rc5]
### Added
- Add `/v1/version` endpoint to retrieve the version
- Add `integration_url` parameter to `/v1/match_query` endpoint and store in the database
- Add localized `description` field to `/v1/target_group` endpoint

### Changed
- Fix admin frontend using an invalid default capacity when creating an organization
- Fix target groups sometimes not being loaded correctly in admin frontend
- Switch production database backend to MongoDB
- Update email templates

### Removed
- Unused email translations

## [1.0.0-rc4]
### Added
- Add production API url to API spec

### Changed
- Frontend now redirects to the login page if not logged in
- Change URLs to point to *.patenmatch.de

## [1.0.0-rc3]
### Added
- Add project prefix to AWS email templates (`AWS__ProjectPrefix` environment variable)

### Changed
- Optimize Terraform configuration

## [1.0.0-rc2]
### Added
- Expose `integration_name` field to AWS email template
- Add missing email templates for Ukranian and English
- Add Terraform configuration for AWS Cloud infrastructure

### Removed
- Unused AWS ECS task definitions (they're not part of the Terraform config)

## [1.0.0-rc1] - 2022-07-01
Initial release candidate. We don't expect larger changes in the public API before the product launch.

### Added
- Add integration guide and provide initial public api specification in OpenAPI format
- Add `integration_name` field to match query endpoint and store it in stats
- Execute integration tests via CI

### Changed
- Rename match query address fields to be more convinient (`location` is now `geo_position` and `address` is now `postal_address`)
- Rename endpoint `/v1/matchquery` to `/v1/match_query` and `/v1/purpose` to `/v1/target_group`
- Rename everything that is related to _purpose_ to _target_group_
- Fix invalid token not leading HTTP 500 rather than HTTP 400

[Unreleased]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha4...HEAD
[1.2.0-alpha4]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha3...v1.2.0-alpha4
[1.2.0-alpha3]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha2...v1.2.0-alpha3
[1.2.0-alpha2]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.2.0-alpha1...v1.2.0-alpha2
[1.2.0-alpha1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.1.1...v1.2.0-alpha1
[1.1.1]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc12...v1.0.0
[1.0.0-rc12]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc11...v1.0.0-rc12
[1.0.0-rc11]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc10...v1.0.0-rc11
[1.0.0-rc10]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc9...v1.0.0-rc10
[1.0.0-rc9]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc8...v1.0.0-rc9
[1.0.0-rc8]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc5...v1.0.0-rc8
[1.0.0-rc5]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc4...v1.0.0-rc5
[1.0.0-rc4]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc3...v1.0.0-rc4
[1.0.0-rc3]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc2...v1.0.0-rc3
[1.0.0-rc2]: https://github.com/jushar/projecttogether-buddy-matching/compare/v1.0.0-rc1...v1.0.0-rc2
[1.0.0-rc1]: https://github.com/jushar/projecttogether-buddy-matching/releases/tag/v1.0.0-rc1
