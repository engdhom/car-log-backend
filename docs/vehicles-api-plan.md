# Vehicles API plan (FR-8 to FR-14)

| Item | Value |
|---|---|
| Date | 21-12-2026 |
| Author | Backend Developer |
| Sources | business/vehicles-feature.md (D-45 to D-75), business/requirements/FR-8 to FR-14, database/entities/vehicles/ |
| Status | Built: all 12 routes live on the Client API (44 live checks passed) |

All routes are under `/api` and need `Authorization: Bearer <accessToken>`, except the two reference lists, which are public. The error shape, `ValidationFailed` and the shared error codes are the same as in [account-api-plan.md](account-api-plan.md). FR-13 (account home) needs no new route: it reads `fullName` from `GET /api/accounts/profile`.

## 1. Endpoints

| # | Route | FR | Body | Success |
|---|---|---|---|---|
| 1 | `GET /api/vehicle-makes` | FR-8 (D-46, D-75) | — | `200 [{ id, nameAr, nameEn }]`, ordered by `nameAr`. "Other" is not a row |
| 2 | `GET /api/vehicle-makes/{makeId}/models` | FR-8 | — | `200 [{ id, nameAr, nameEn }]`, ordered by `nameAr`; an unknown make gives `[]` |
| 3 | `GET /api/vehicles` | FR-9 | — | `200 [VehicleCard]`, see section 3 for the order |
| 4 | `GET /api/vehicles/{vehicleId}` | FR-10, FR-14 | — | `200 VehicleDetails` |
| 5 | `POST /api/vehicles` | FR-8, FR-14 | `VehicleInput` + optional `transferCode` | `201 { vehicleId, outcome }` with `Location: /api/vehicles/{vehicleId}` |
| 6 | `PUT /api/vehicles/{vehicleId}` | FR-11 | `VehicleInput` (every field replaces the stored one) | `200 VehicleDetails` |
| 7 | `DELETE /api/vehicles/{vehicleId}` | FR-12 | — | `204`, also when it was already deleted or is not the user's (nothing is revealed) |
| 8 | `POST /api/vehicles/{vehicleId}/mark-sold` | FR-14 | — | `200 { markedSoldAt, transferCode, transferCodeExpiresAt }`. The only time this code is returned (D-76) |
| 9 | `POST /api/vehicles/{vehicleId}/transfer-code` | FR-14 ("New code") | — | `200 { transferCode, transferCodeExpiresAt }`; the old code stops at once. Also the only time this code is returned (D-76) |
| 10 | `POST /api/vehicles/{vehicleId}/cancel-sale` | FR-14 (D-66) | — | `204` |
| 11 | `GET /api/vehicles/sold-copies/{copyId}` | FR-10, FR-14 (D-65) | — | `200 SoldCopyDetails` (read only) |
| 12 | `DELETE /api/vehicles/sold-copies/{copyId}` | FR-12, FR-14 | — | `204`; the new owner is not affected |

Taking over a sold vehicle has no route of its own: it is route 5 again with `transferCode` (FR-14 rules 14 to 17).

## 2. Shapes

### VehicleInput (routes 5 and 6)

| Field | Type | Rule |
|---|---|---|
| `makeId` | Guid or null | From route 1. Exactly one of `makeId` and `makeOtherName` |
| `makeOtherName` | string or null | "Other": 2 to 50 characters after trimming |
| `modelId` | Guid or null | A model of `makeId` (route 2). Exactly one of `modelId` and `modelOtherName`. Must be null when the make is "Other" |
| `modelOtherName` | string or null | 1 to 50 characters after trimming |
| `modelYear` | int | 1950 to next calendar year (D-47) |
| `plate` | `{ letters, digits }` | See "Plate" below |
| `color` | enum or null | `White`, `Black`, `Silver`, `Grey`, `Red`, `Blue`, `Green`, `Brown`, `Beige`, `Gold`, `Yellow`, `Orange`, `Other` |
| `colorOtherName` | string or null | Only with `Other`: 2 to 30 characters |
| `nickname` | string or null | 1 to 30 characters after trimming; empty means null |
| `vin` | string or null | Trimmed and upper-cased; 17 of `A-Z 0-9` without `I O Q`; empty means null |
| `odometerKm` | int or null | 0 to 2,000,000. The website converts digits and removes separators before sending |
| `engineType` | enum or null | `Petrol`, `Diesel`, `Hybrid`, `Electric` |
| `fuelGrade` | enum or null | `Octane91`, `Octane95`; only with `Petrol` or `Hybrid` |
| `transferCode` | string or null | Route 5 only, 8 digits; Arabic digits and spaces are accepted |

Enums travel as names, as in the account API. Lowering the odometer is allowed (D-54); the confirmation question is a website step.

### Plate (D-48, D-69)

- Sent and returned as `{ letters, digits }`, matching the component package.
- The server normalises before validation and before the uniqueness check: English letters to their Arabic pair, `أ إ آ` to `ا`, `ه`/`هـ`/`ھ`/`ہ` to `ه`, `ي`/`ی` to `ى`, `ک` to `ك` (D-77), spaces removed; Arabic-Indic and Persian digits converted, leading zeros removed (`0123` becomes `123`).
- Returned `letters` are the stored Arabic letters without spaces or tatweel, for example `"ابح"`; `digits` are Western digits, for example `"1234"`. Showing both scripts and the tatweel on `ه` is the website's job.

### VehicleCard (route 3)

`{ kind, id, nickname, make, makeOtherName, model, modelOtherName, modelYear, plate, color, colorOtherName, status, markedSoldAt }`

- `kind`: `Vehicle` (open with route 4) or `SoldCopy` (open with route 11).
- `make` and `model`: `{ id, nameAr, nameEn }` or null, with the matching `...OtherName` when null.
- `status`: `Active` or `Sold` for `Vehicle`; always `Sold` for `SoldCopy`.

### VehicleDetails (routes 4 and 6)

All `VehicleCard` fields (without `kind`), plus `vin`, `odometerKm`, `engineType`, `fuelGrade`, `addedAt` (start of this user's ownership), and:

- `transferCodeExpiresAt`: only while `status` is `Sold`, otherwise null. The code itself is never shown again: only its hash is stored (D-76, FR-14 rules 6, 6a).
- `transferCodeExpiredNotice`: true once, on the first read after the code expired and the vehicle returned to the seller (D-74, FR-14 rule 13); false afterwards.

### SoldCopyDetails (route 11)

The vehicle fields as on the sale day plus `markedSoldAt`. No code, no buttons, nothing about the buyer (D-65, D-67).

### Add outcome (route 5)

`outcome` is one of:

- `Created`: a new vehicle ("Vehicle added").
- `SaleCancelled`: the plate was the user's own sold vehicle nobody took; the sale is cancelled and the saved details stay; the form values are not used ("The sale has been cancelled and the vehicle is yours again", D-66).
- `Transferred`: the correct transfer code; the vehicle moved with its saved details, only `nickname` comes from the form ("Vehicle added with its full details", D-67, D-68).

## 3. List order (FR-9)

1. The user's active vehicles, newest ownership first.
2. The user's vehicles marked sold that nobody took, newest sale first.
3. The user's read-only sold copies, newest sale first.

Deleted vehicles and deleted copies never appear.

## 4. Error codes

| Status | Code | When | Extra fields |
|---|---|---|---|
| 400 | `ValidationFailed` | Field rules, one code per field (section 5) | `errors` |
| 400 | `InvalidReference` | `makeId` or `modelId` is not in the list, or the model is not of that make | `field` |
| 404 | `VehicleNotFound` | Not the user's, deleted, or unknown id (FR-10 rule 7, nothing revealed) | — |
| 409 | `PlateAlreadyYours` | The user already has an active vehicle with this plate | — |
| 409 | `PlateRegisteredElsewhere` | Active in another account, or (on edit) sold in another account (D-62) | — |
| 409 | `TransferCodeRequired` | Add: the plate is sold in another account and no `transferCode` was sent (D-68) | — |
| 400 | `TransferCodeIncorrect` | Wrong, replaced or cancelled code | `attemptsLeft` |
| 429 | `TransferCodeLocked` | 5 wrong codes by this user for this vehicle within 15 minutes (D-73); also sent with the `Retry-After` header in seconds | `retryAfterMinutes` |
| 409 | `VehicleSold` | Edit, mark sold or similar on a vehicle marked sold ("A sold vehicle cannot be edited") | — |
| 409 | `VehicleNotSold` | New code or cancel sale on a vehicle that is not marked sold | — |

**Intended disclosure (Team Leader review):** on add, a plate registered in another account answers `TransferCodeRequired` when it is marked sold and `PlateRegisteredElsewhere` otherwise, so whoever types a plate learns whether it is waiting for a buyer. This is intended: the buyer must know that a code is needed. Nothing else about the vehicle or its owner is revealed, and the code is guarded by the lock above.

Two buyers with the correct code at the same time: the first wins and the second gets `409 PlateRegisteredElsewhere` (the database unique index on the current ownership decides).

## 5. Validation rule codes

`MakeRequired`, `MakeOtherNameLength`, `ModelRequired`, `ModelOtherNameLength`, `ModelYearRange`, `PlateLettersRequired`, `PlateLettersInvalid`, `PlateDigitsRequired`, `PlateDigitsInvalid`, `PlateDigitsAllZeros`, `ColorOtherNameLength`, `NicknameLength`, `VinLength`, `VinForbiddenLetters`, `OdometerRange`, `FuelGradeNotAllowed`, `TransferCodeFormat`. Each field returns only its first failing rule. The keys in `errors` are the JSON field names; the plate keys are `plate.letters` and `plate.digits`.

Order of the checks on add (D-78, plate first):

1. The plate is normalised and checked on its own. When it is valid and belongs to a vehicle marked sold in another account, no other field is checked: without `transferCode` the answer is `409 TransferCodeRequired`; with it, only `transferCode` (`TransferCodeFormat`) and `nickname` (`NicknameLength`) are validated, then the code itself. So the buyer may send only `plate`, `transferCode` and `nickname`; the other fields may be null and `modelYear` 0.
2. Every other case (invalid plate, free plate, the user's own plate, a plate active in another account): field rules (`ValidationFailed`, all fields), then the reference lists (`InvalidReference`), then `PlateAlreadyYours`, `SaleCancelled` or `PlateRegisteredElsewhere`.

There is no route that checks a plate alone (D-78). On edit, `VehicleNotFound` and `VehicleSold` come before the field rules, then the reference lists, then the plate.

## 6. Server rules (summary)

- Ownership comes only from `VehicleOwnerships` (the open row). Every route checks that the signed-in user is the current owner, or the copy owner for routes 11 and 12.
- Add, take over, delete and cancel-on-delete each run in one transaction (one `SaveChanges`).
- Mark sold keeps the seller's ownership open; take-over writes the seller's `SoldVehicleCopy`, ends the seller's ownership with `Sold`, opens the buyer's, sets the vehicle back to `Active` with the buyer's nickname.
- Transfer code: 8 random digits, unique among valid codes, valid 30 days, only its hash is stored, never emailed. Wrong attempts are counted per user and vehicle; they never cancel the seller's code (D-73).
- Expiry (D-74) is applied when the vehicle is read or its plate is looked up: an expired code returns the vehicle to `Active` for the seller, the plate stays reserved, and the one-time notice is set. No background job.
- Deleting a sold vehicle nobody took cancels the sale and frees the plate (FR-12 rule 6).
- Last save wins on edit (D-59), no row version.

## 7. Dependencies

| From | What | Status |
|---|---|---|
| DB Administrator | Transfer code as columns on `Vehicles` (`TransferCodeHash`, `TransferCodeExpiresAt`, `SaleExpiredNoticeAt`) and the table `TransferCodeFailedAttempts` (D-73, D-74, D-76) | Done |
| DB Administrator | Makes and models seed (54 makes, 368 models) | Done |

## 8. Order of work

1. Entities, configurations and migration for makes, models, vehicles, ownerships and sold copies; DBA reviews the SQL. Seed makes and models.
2. Reference lists (routes 1, 2).
3. Add, list, details, edit, delete (routes 3 to 7).
4. Mark sold, new code, cancel sale, sold copies, take-over with the code (routes 8 to 12), once the transfer-code design is ready.
5. Live checks on 5210, commit and push per step, and a message to QA after each feature.
