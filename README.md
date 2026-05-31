# OTP Auth Sample

A minimal ASP.NET Core (.NET 10) sample that demonstrates **Time-based One-Time Password (TOTP)** two-factor authentication. It generates a QR code you can scan with an authenticator app (Google Authenticator, Microsoft Authenticator, Authy, etc.) and validates the 6-digit codes those apps produce.

## How it works

1. On first run the app generates a random secret key and persists it to `secret.key` so it survives restarts.
2. `GET /otp/qrcode` returns a QR code encoding an `otpauth://totp/...` URI built from that secret.
3. You scan the QR code with an authenticator app, which then generates a rotating 6-digit code every 30 seconds.
4. `POST /otp/validate` verifies a submitted code against the secret using [Otp.NET](https://github.com/kspearrin/Otp.NET).

The TOTP parameters are: **SHA1**, **6 digits**, **30-second period** (the standard defaults supported by all common authenticator apps).

## Tech stack

- ASP.NET Core Minimal APIs (.NET 10)
- [Otp.NET](https://www.nuget.org/packages/Otp.NET) — TOTP generation/validation
- [QRCoder](https://www.nuget.org/packages/QRCoder) — QR code image generation

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- An authenticator app on your phone

### Run

```bash
cd Otp.Auth.Sample
dotnet run
```

By default the app listens on:

- HTTPS: `https://localhost:7118`
- HTTP:  `http://localhost:5158`

## API

### 1. Get the QR code

```http
GET /otp/qrcode
```

Returns a `image/png` QR code. Open it in a browser and scan it with your authenticator app:

```
https://localhost:7118/otp/qrcode
```

### 2. Validate a code

```http
POST /otp/validate
Content-Type: application/json

{
  "code": "123456"
}
```

Example:

```bash
curl --location 'https://localhost:7118/otp/validate' \
  --header 'Content-Type: application/json' \
  --data '{ "code": "123456" }'
```

Response:

```json
{ "isValid": true }
```

> A ±1 time-step verification window is used, so minor clock drift between your phone and your machine is tolerated. If validation always fails, make sure your device clock is accurate and that you re-scanned the QR code after any change to `secret.key`.

## Notes & production considerations

This is a learning sample, not production-ready code:

- **One secret per user.** This sample uses a single shared secret. A real system stores one secret **per user**.
- **Encrypt secrets at rest.** The secret is saved as plaintext in `secret.key` (which is git-ignored). In production, store secrets encrypted in a secure store (e.g. a database column protected by a KMS / Data Protection).
- **Add rate limiting** on the validate endpoint to mitigate brute-force attempts.

## License

Provided as-is for educational purposes.
