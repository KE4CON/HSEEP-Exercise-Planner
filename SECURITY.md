# Security and Data Handling Policy

*Status: draft — the application is in planning; this describes intended, by-design behavior and will be
kept in step with the code as it is built.*

## 1. General posture

- **Offline-first.** The core application runs entirely on your computer with no backend, no account, and
  no telemetry. With no optional feature enabled, it makes no network connections.
- **Local data ownership.** Each exercise is a local file you own. Settings live in your OS user-profile
  directory. Nothing is uploaded.
- **No "phone home."** No analytics, no identifiers, no crash-reporting service.
- **Least surprise.** The app will never transmit, publish, or share your exercise material on its own.
  Export/sharing happens only when you explicitly do it.

## 2. Sensitive exercise material (FOUO / handling)

Exercise documents may contain For Official Use Only or otherwise handling-restricted content, plus
participant contact information. The application:
- keeps all exercise content local unless you export or share a document yourself;
- carries any handling/FOUO markings you set into the generated documents;
- does not index, transmit, or back up your content to any external service.

Operators remain responsible for storing and distributing generated documents according to their
organization's handling rules.

## 3. Future network features

If a later version adds any network capability (e.g. fetching a reference list), it will be **opt-in and
off by default**, will contact only the specific service required for the feature you enabled, over
HTTPS, and will be documented here before release.

## 4. Known limitations

- The application is at the **planning stage**; no code exists yet, so no implementation has been
  security-reviewed. This document states design intent, not audited behavior.
- Exercise files are stored as plain local files protected by your operating-system file permissions
  (not encrypted at rest in the initial design). Store sensitive exercises accordingly.

## 5. Reporting a concern

Found a security or data-handling issue? Contact the author (KE4CON) directly rather than filing it in a
public tracker, so it can be addressed before disclosure.

*Not affiliated with or endorsed by FEMA.*
