# Code signing policy

## Current status

SoundPanel release installers are not digitally signed. The SignPath Foundation declined our application because the project has not yet established enough public trust and visibility. We plan to reapply after building broader community adoption. A release will be described as signed only after an application is accepted and its signature verifies successfully.

Official release files are published only on the [SoundPanel GitHub Releases page](https://github.com/xybtz/SoundPanel/releases). For each release, users should download from that page and check the version and SHA-256 listed with the release.

## Project roles

- Committer and reviewer: [@xybtz](https://github.com/xybtz), repository owner.
- Signing approver: [@xybtz](https://github.com/xybtz), repository owner.
- Changes proposed by other contributors must be reviewed before they are merged.

If accepted by SignPath Foundation, each release signing request will require manual approval by the signing approver.

## Privacy and third-party software

SoundPanel processes microphone and soundboard audio locally. It does not send audio or personal information to networked services. Network access is used only when the installer is explicitly asked to install VB-CABLE: it downloads the vendor's driver package from the official VB-Audio host and verifies a pinned SHA-256 before running the vendor-signed installer. The VB-CABLE package is not embedded in SoundPanel's setup executable.

VB-CABLE is a separate VB-Audio donationware product with its own terms. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
