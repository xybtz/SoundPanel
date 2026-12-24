# Third-party notices

SoundPanel uses the following open-source packages:

- **NAudio 3.4.0** and its NAudio packages — MIT License. <https://github.com/naudio/NAudio>
- **YellowDogMan.RRNoise.NET 0.1.6** — MIT License. <https://github.com/Yellow-Dog-Man/RNNoise.Net>
- **System.Numerics.Tensors 9.0.0** — MIT License. <https://github.com/dotnet/runtime>

## VB-CABLE

When the user selects the optional driver task, the Windows installer downloads the unmodified **VB-CABLE Driver Pack 46** from VB-Audio's official host, verifies its pinned SHA-256, and runs the vendor installer. The driver package is downloaded at install time and is not embedded in SoundPanel's setup executable or source repository. VB-CABLE is a separate VB-Audio donationware product and is not covered by SoundPanel's MIT license. The installer and documentation identify VB-Audio as its publisher and link to the official download and licensing pages.

- Product and official download: <https://vb-audio.com/Cable/>
- Distribution terms: <https://vb-audio.com/Services/licensing.htm>
- VB-CABLE is donationware; users can support VB-Audio or obtain a license through its website.

The optional driver download is intended for personal/community use where users can see the VB-Audio notice and support the vendor. Organizations distributing or using it professionally should review VB-Audio's license requirements.
