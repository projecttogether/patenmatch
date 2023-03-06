# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2023-03-06
No additional changes.

## [2.0.0-rc4] - 2023-02-28
### Changed
- (api) Sort non-contacted list details view by the match stat date (in descending order)
- (user-frontend) Add Matamo tracking

## [2.0.0-rc3] - 2023-02-20
### Changed
- (api) Assign organizations a logo UUID to bypass S3's eventual cache consistency
- (api) Increase logo size to 128x128px
- (api) Add two weeks max. to organization emails

## [2.0.0-rc2] - 2023-02-14
### Added
- (api) Scale organization logo during upload and convert it to webp
- (user-frontend) Add hCaptcha section to privacy policy
- (admin-frontend) Add logo preview

### Changed
- (api) (user-frontend) (admin-frontend) Update dependencies
- (api) Fix ordering of non-contacted QA stats

### Removed
- (docs) Remove public api spec and integration example (we no longer maintain it, because integration is not a goal anymore)

## [2.0.0-rc1] - 2023-02-07
### Added
- (user-frontend) (api) Add hCaptcha to contact organization form (locals)
- (user-frontend) Add custom 404 page
- (api) Store stats when contacting an organization
- (api-integration-tests) Add API integration tests for the locals endpoint and workflow
- (admin-frontend) (api) Add new locals organization properties
- (admin-frontend) (api) Implement logo upload
- (user-frontend) Implement locals page with search/filter bar with mock data
- (user-frontend) Implement locals contact organization popup with mock data
- (api) Implement locals match search algorithm and associated API endpoints
- (api) Add endpoint to contact organization after a successful search
- (api) Send a confirmation email to the user when contacting the organization

## [1.4.1] - 2023-01-14
### Added
- (api) Implement token expired error page
- (user-frontend) Add organization registration page to navbar
- (user-frontend) Add redirect from /form-ua /uk (these links are used on the Germany4Ukraine page)

### Changed
- (api) Update translations
- (api) Fix QA emails being sent even if the user has not been matched
- (user-frontend) Fix word breaks on landing page

## [1.4.0] - 2022-12-13
### Added
- (user-frontend) Localize footer
- (api) Implement match score randomization
- (user-frontend) Auto-generate privacy policy organization list
- (user-frontend) Add info page for organizations

### Changed
- (api) Fix normal organizations not being converted correctly to global organizations.
  This has already been fixed manually for existing organizations.

## [1.3.0] - 2022-12-12
### Added
- (api) Add `/v1/organization/for_privacy_policy` endpoint to query the organizations for the privacy policy list
- (user-frontend) Implement new user frontend

### Changed
- (admin-frontend) Update Angular to 15.0.2
- (api) Update translations

### Removed
- (operation) Remove unused AWS SES email templates
- (operation) Remove unused Knative deployment files

## [1.2.1] - 2022-11-10
### Changed
- (api) Hotfix QA process not anonymizing as expected

## [1.2.0] - 2022-11-10
### Added
- (admin frontend) If the URL host contains `staging`, we also use the staging API url now
- (admin frontend) Add test frontend link to menu
- (admin-frontend) Allow organizations with distance = 0km
- (api) (admin-frontend) Organization can now be enabled/disabled (when disabled they are no longer part of the match process)
- (api) (admin-frontend) Implement QA process incl. non-contacted list in admin frontend
- (api) Implement localization based upon i18next
- (api) Fallback to English if translation is not available in target language
- (api) Add delay to email sending to not exceed AWS thresholds
- (api) Update translations and add new languages: fr, ps, ru, tr, fa
- (operation) Build docs automatically on version tag push
- (tools) Add tool to convert multilingual CSV files to i18next JSON

### Changed
- (admin frontend) Add small bottom margin to organization list table
- (admin-frontend) Rename folder to `AdminFrontend` to avoid confusion with the `UserFrontend`
- (api) Architecture clean ups
- (api) Use app-internal template engine for emails instead of relying on AWS SES here. This also fixes a (non-critical) XSS vulnerability.
- (api) Rename Ukranian language code from ua to uk to comply with ISO 639-1
- (api) Fix unhandled exception when an expired token is passed
- (api) Increase confirmation link (token) expiration to 72h (from 24h)
- (api) Increase confirmation token lifetime to 5 days and QA token to 6 months
- (api) Expose `/v1/testing/template` endpoint to staging environment to test the templates

### Removed
- (api) Remove support for MongoDB (it's not worth the maintenance costs anymore)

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


[Unreleased]: https://github.com/projecttogether/patenmatch/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/projecttogether/patenmatch/compare/v2.0.0-rc4...v2.0.0
[2.0.0-rc4]: https://github.com/projecttogether/patenmatch/compare/v2.0.0-rc3...v2.0.0-rc4
[2.0.0-rc3]: https://github.com/projecttogether/patenmatch/compare/v2.0.0-rc2...v2.0.0-rc3
[2.0.0-rc2]: https://github.com/projecttogether/patenmatch/compare/v2.0.0-rc1...v2.0.0-rc2
[2.0.0-rc1]: https://github.com/projecttogether/patenmatch/compare/v1.4.1...v2.0.0-rc1
[1.4.1]: https://github.com/projecttogether/patenmatch/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/projecttogether/patenmatch/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/projecttogether/patenmatch/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/projecttogether/patenmatch/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/projecttogether/patenmatch/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/projecttogether/patenmatch/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/projecttogether/patenmatch/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/projecttogether/patenmatch/compare/v1.0.0-rc12...v1.0.0
