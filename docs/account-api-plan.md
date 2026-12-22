# Account API plan (FR-1 to FR-7, decisions D-1 to D-24)

| Item | Value |
|---|---|
| Date | 2026-12-21 |
| Author | Backend Developer |
| Status | Approved by Team Leader on behalf of the owner (2026-12-21); the owner reviews A1 to A7 in the final report |
| Host | `CarLog.Client.Api` only (website now, mobile later with no change, D-17) |

## 1. Endpoints

All routes are under `/api`. Bodies are JSON. Protected routes need `Authorization: Bearer <accessToken>`.

| # | Method and route | Auth | FR | Body in | 200 body out |
|---|---|---|---|---|---|
| 1 | `POST /api/accounts/register` | — | FR-1 | `fullName, email, password, confirmPassword, hasAcceptedLegalDocuments` | `email, codeDeliveryStatus, resendAvailableInSeconds` |
| 2 | `POST /api/accounts/email-confirmation/confirm` | — | FR-2 | `email, code` | — (204) |
| 3 | `POST /api/accounts/email-confirmation/resend` | — | FR-2 | `email` | `codeDeliveryStatus, resendAvailableInSeconds` |
| 4 | `POST /api/accounts/sign-in` | — | FR-3 | `email, password` | `accessToken, accessTokenExpiresAt, refreshToken, refreshTokenExpiresAt` |
| 5 | `POST /api/accounts/refresh` | — | FR-3 (D-8) | `refreshToken` | same as 4 (new pair, old refresh token revoked) |
| 6 | `POST /api/accounts/sign-out` | — (the refresh token is the proof, Q-13) | FR-4 | `refreshToken` | — (204) |
| 7 | `GET /api/accounts/profile` | Bearer | FR-5 | — | `fullName, email, country, region, city, phoneNumber, gender, completedOptionalCount, totalOptionalCount` |
| 8 | `PUT /api/accounts/profile` | Bearer | FR-6 | `fullName, countryId?, regionId?, cityId?, phoneNumber?, gender?` | same as 7 |
| 9 | `POST /api/accounts/password-reset/request` | — | FR-7 step 1 | `email` | — (202, always the same, D-18) |
| 10 | `POST /api/accounts/password-reset/resend` | — | FR-7 step 2 | `email` | `codeDeliveryStatus, resendAvailableInSeconds` (here the limits are shown) |
| 11 | `POST /api/accounts/password-reset/confirm` | — | FR-7 step 2 | `email, code, newPassword, confirmNewPassword` | — (204) |
| 12 | `GET /api/locations/countries` | — | FR-6 | — | `[{ id, nameAr, nameEn, callingCode, hasRegions }]` (callingCode such as `+966`, or null; the mobile code list uses the non-null ones, D-61), Saudi Arabia first then Arabic order |
| 13 | `GET /api/locations/countries/{countryId}/regions` | — | FR-6 | — | `[{ id, nameAr, nameEn }]` |
| 14 | `GET /api/locations/regions/{regionId}/cities` | — | FR-6 | — | `[{ id, nameAr, nameEn }]` |
| 15 | `GET /api/legal-documents/{kind}` (`terms` or `privacy`) | — | FR-1 (D-23) | — | `kind, version, content, publishedAt` of the current version |

Sign-in with correct credentials on an unconfirmed email (D-6) returns `403` with code `EmailNotConfirmed` plus `resendAvailableInSeconds`; the client opens the confirmation page.

## 2. Error contract

Every error is RFC 7807 ProblemDetails with a stable `code`. The frontends map the code to the Arabic text in the FR files (D-16); the server never sends UI text.

| Status | `code` | Extra fields | Used by |
|---|---|---|---|
| 400 | `ValidationFailed` | `errors: { field: [ruleCode] }` | all |
| 409 | `EmailAlreadyRegistered` | — | 1 |
| 400 | `CodeIncorrect` | `attemptsLeft` | 2, 11 |
| 400 | `CodeAttemptsExceeded` | — | 2, 11 |
| 400 | `CodeExpired` | — | 2, 11 |
| 429 | `ResendCooldown` | `retryAfterSeconds` | 3, 10 |
| 429 | `HourlyCodeLimit` | `retryAfterMinutes` | 3, 10 |
| 409 | `EmailAlreadyConfirmed` | — | 2, 3 |
| 401 | `InvalidCredentials` | — | 4 |
| 403 | `EmailNotConfirmed` | `resendAvailableInSeconds` | 4 |
| 429 | `SignInLocked` | `retryAfterMinutes` | 4 |
| 401 | `SessionExpired` | — | 5, protected routes |
| 400 | `InvalidLocation` | `field` | 8 |
| 500 | `UnexpectedError` | — | all |

Validation rule codes (examples): `FullNameRequired`, `FullNameLength`, `FullNameLetters`, `EmailRequired`, `EmailFormat`, `PasswordRequired`, `PasswordLength`, `PasswordLetterAndDigit`, `PasswordEqualsEmail`, `PasswordsDoNotMatch`, `LegalDocumentsNotAccepted`, `CodeFormat`, `PhoneNumberInvalid`.

## 3. Server rules (summary)

- Email trimmed and lower-cased; full name trimmed and inner spaces collapsed; Arabic-Indic digits converted in code and phone fields.
- Phone (BUG-WEB-01): a Saudi number is exactly `+9665` and 8 digits. Any other number must also start with the `callingCode` of a country in `GET /api/locations/countries`, else `PhoneNumberInvalid`. One national `0` right after the longest matching code is removed, so `+20` `0100…` is saved `+20100…`; Italy `+39` keeps its zero (D-79). Lengths per country are not checked by the server.
- OTP: 8 digits, 10 minutes, 120 s cooldown, 5 wrong attempts, 5 codes per email per hour, new code cancels old; confirmation and reset codes are separate purposes (D-1, D-19). Codes are stored hashed.
- Sign-in lock: 5 failures per email in 15 minutes locks 15 minutes (D-7). Per-IP limit: ASP.NET Core rate limiter on the anonymous account routes.
- Session: JWT access token 60 minutes; refresh token 30 days, rotated on every use, stored hashed; reuse of a revoked token revokes the whole family. Sign-out revokes this device only (FR-4); password reset revokes all (D-20).
- Password reset success: clears the sign-in lock, confirms an unconfirmed email (D-21), sends the change notice (D-22).
- Consent (D-23): registration is refused with `LegalDocumentsNotAccepted` unless `hasAcceptedLegalDocuments` is true; the server records the acceptance time and the current version of each document (it does not trust a version sent by the client). Tables follow the DB Administrator design.
- Support email (D-24): read from configuration `Support:Email` (temporary `support@carlog.example`), never hard-coded.
- Passwords never logged; request logging does not log bodies.

## 4. Architecture decisions needing approval

| # | Decision | Recommendation | Alternative |
|---|---|---|---|
| A1 | Access token | JWT, package `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.x | — |
| A2 | Password hashing | `PasswordHasher<T>` from `Microsoft.Extensions.Identity.Core` 10.0.x (PBKDF2, salted), without the rest of Identity | Argon2 library |
| A3 | Sending email | `MailKit` behind `IEmailSender`; dev uses Mailpit in Docker (SMTP 1025, UI 8025) | built-in `SmtpClient` (no package, but Microsoft no longer recommends it) |
| A4 | Refresh token transport | In the JSON body for both website and mobile (one contract, KISS). **Chosen.** An HttpOnly cookie for the website stays possible later | HttpOnly cookie for the website only (safer against XSS, two code paths) |
| A5 | Business errors | One `AppException(code, status, extras)` in Application, mapped by the global handler to the contract in section 2 | Result type returned by every use case |
| A6 | Time | `TimeProvider` injected everywhere, so tests control the clock | `DateTime.UtcNow` |
| A7 | Folders | `Features/Client/Accounts/<Feature>`, `Features/Client/Locations/<Feature>` and `Features/Client/LegalDocuments/<Feature>`; endpoints `AccountEndpoints`, `LocationEndpoints` and `LegalDocumentEndpoints` in Client.Api | — |

## 5. Order of work

1. Now (no tables): DTOs, validators, error contract, email sender, password hasher, JWT and rate-limit setup, empty endpoints.
2. After the DB Administrator delivers: entities, configurations, audit interceptor and soft-delete filter, repositories, migration (reviewed by DB Administrator), use cases.
3. Live run against Mailpit, then hand-over to Team Leader and Quality Assurance per feature.

## Response details added during implementation

- `codeDeliveryStatus` is one of `Sent`, `SendFailed`, `PreviousCodeStillValid` (120-second cooldown, the previous code still works) or `HourlyLimitReached`. `resendAvailableInSeconds` is the wait before "Resend". The same two values come with `403 EmailNotConfirmed` on sign-in.
- Profile `country`, `region` and `city` are `{ id, nameAr, nameEn }` or `null`. `totalOptionalCount` is 5, or 3 when the chosen country has no regions (D-36).
- Enums travel as names (`"Male"`, `"Female"`); numbers are refused.
- A body that is not valid JSON gives `400` with code `InvalidRequestBody`.
- Validation rule codes per field (first failing rule only): `FullNameRequired`, `FullNameLength`, `FullNameLetters`; `EmailRequired`, `EmailFormat`; `PasswordRequired`, `PasswordLength`, `PasswordForbiddenCharacter`, `PasswordLetterAndDigit`, `PasswordEqualsEmail`; `PasswordsDoNotMatch`; `LegalDocumentsNotAccepted`; `CodeRequired`, `CodeFormat`; `PhoneNumberInvalid`; `GenderInvalid`; `RefreshTokenRequired`.
- The phone number is sent with its country code. For `+966` the server also accepts a leading `0` or a repeated `966` after the code, Arabic digits, spaces and hyphens, and stores `+9665XXXXXXXX`.

## Answers to the QA contract questions (21-12-2026)

- **Q-7:** a code in the wrong shape (`CodeFormat`) fails validation before the code is checked, so it is not a wrong attempt.
- **Q-9:** the fifth wrong attempt itself returns `CodeAttemptsExceeded`; `CodeIncorrect` comes with `attemptsLeft` 4 to 1 only.
- **Q-10:** `register` (200) and `sign-in` (`403 EmailNotConfirmed`) carry `codeDeliveryStatus: "HourlyLimitReached"` and `resendAvailableInSeconds`, the seconds until the oldest code of the hour leaves the window. Minutes shown = seconds / 60 rounded up.
- **Q-11:** unknown email: `email-confirmation/confirm` → `400 CodeExpired` (the same as a registered email with no valid code); `email-confirmation/resend` and `password-reset/resend` → `200 { codeDeliveryStatus: "Sent", resendAvailableInSeconds: 120 }`, the same as a first send. Known limit: a second resend within 120 seconds gives `429` only for a registered email. This is accepted because registration already reveals a confirmed email (`409 EmailAlreadyRegistered`, FR-1).
- **Q-13:** `sign-out` needs no access token; the refresh token in the body is the proof, so it works after the access token expires. An unknown token still returns 204.
- **Q-14:** durations are configuration in the `Account` section (`CodeLifetime`, `CodeResendCooldown`, `CodeLimitWindow`, `RefreshTokenLifetime`, `SignInLockWindow`, as `hh:mm:ss`), and the access token in `Jwt:AccessTokenLifetimeMinutes`. Example: `Account__CodeResendCooldown=00:00:05 dotnet run`. The committed values are the decisions.
- **Q-18:** the profile has `totalOptionalCount` (5, or 3 when the chosen country has no regions).
- **Q-23:** each field returns only its first failing rule code, in the D-43 order. `confirmPassword` is compared after NFC. A lone surrogate half in a JSON string is refused by the JSON reader → `400 InvalidRequestBody`; never 500.
- **Q-24:** the per-IP limit is configuration in `RateLimiting` (`PermitLimit` 30, `Window` 00:01:00). Behind nginx the address comes from `X-Forwarded-For`, trusted only from loopback and from `ForwardedHeaders:KnownProxies`. The 429 code is `TooManyRequests`.

## Error codes not tied to one feature

| Status | Code | When |
|---|---|---|
| 400 | `ValidationFailed` | One or more fields failed; `errors` holds one rule code per field |
| 400 | `InvalidRequestBody` | The body is not valid JSON or does not fit the shape |
| 401 | `SessionExpired` | Missing, invalid or expired access token, or an invalid refresh token |
| 409 | `ConcurrencyConflict` | A parallel request changed or inserted the same data first, for example two confirmation attempts on the same code at the same moment (INFO-BE-01). The client reloads or tries again |
| 415 | `UnsupportedMediaType` | A body sent without `Content-Type: application/json` |
| 429 | `TooManyRequests` | The per-IP limit of the anonymous account routes. Every 429 (also `ResendCooldown`, `HourlyCodeLimit`, `SignInLocked`) carries the `Retry-After` header in seconds |
| 500 | `UnexpectedError` | Anything unexpected; details are only in the server log |

## Refresh token for the website: HttpOnly cookie (A4, Q-17, 21-12-2026)

The website keeps the refresh token where its scripts cannot read it; the mobile app keeps the JSON body.

- **Website:** sends the header `X-Client-Type: web` on `sign-in`, `refresh` and `sign-out`.
  - `sign-in` and `refresh` set the cookie `carlog_refresh_token` (`HttpOnly; Secure; SameSite=Strict; Path=/api/accounts`, expires with the token) and return `refreshToken: null` in the body. `refreshTokenExpiresAt` is still returned.
  - `refresh` and `sign-out` need no body; the token is read from the cookie. `sign-out` also deletes the cookie.
  - The access token stays in memory only, never in `localStorage`. After a page reload, call `refresh` to get a new one.
  - Without a cookie, `refresh` returns `400 ValidationFailed` (`refreshToken: RefreshTokenRequired`); an invalid cookie gives `401 SessionExpired`. Both mean "signed out".
  - The website calls the API from the same origin (the Vite proxy in development, nginx in production), so no CORS is needed.
- **Mobile:** no header. The token comes in the body and is sent in the body, as before.
