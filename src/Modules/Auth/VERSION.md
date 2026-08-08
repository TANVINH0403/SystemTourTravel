# Auth Module Version

Current version: `1.0.0`

Release date: `2026-07-26`

This is the current Auth baseline:

- Versioned route prefix `/api/v1/auth`
- Password login
- Google login
- Refresh token
- Email OTP verification
- Redis OTP storage
- RBAC authorization
- Permission management
- Role management
- Staff account management
- Rate limiting
- SMTP retry policy
- Auth monitoring
- Health checks

Versioning rule:

- Patch, for example `1.0.1`: bug fix, no API contract change.
- Minor, for example `1.1.0`: new backward-compatible feature.
- Major, for example `2.0.0`: breaking API/database behavior change.
