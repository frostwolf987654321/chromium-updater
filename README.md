# chromium updater
Updates chromium to the latest snapshot version for Windows
# description
If you downloaded Chromium from https://www.chromium.org/getting-involved/download-chromium/#not-as-easy-steps , or from https://www.chromium.org/getting-involved/download-chromium/#easy-point-and-click-for-latest-build , those builds dont have auto update feature. This project aims to update and open latest chromium snapshot version with one click.
# installing
Download latest release from releases page (https://github.com/frostwolf987654321/chromium-updater/releases)
# compile the project
* download and install Microsoft .NET SDK 10.X.X (https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
* download project files (https://github.com/frostwolf987654321/chromium-updater/archive/refs/heads/main.zip)
* extract files
* open powershell and add nuget (package manager for the .NET) "dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org"
* open powershell in the extracted folder. example: ("cd "$env:USERPROFILE\Downloads\chromium-autoupdate-main")
* in powershell, type: "dotnet publish -c Release"
* executable file should be "...bin\Release\net10.0\win-x64\publish\ > here < "
* SHA256checksum: 5c54352d9a5ff642e055bc0b80fd9862ac41ed520462a7f35f531a045bfe40a3  ChromiumUpdater.exe
# help
* check logs for error C:\Users\%USERPROFILE%\AppData\Local\ChromiumSnap\update.log
# License
This project is licensed under the GNU General Public License v3.0 see the LICENSE.md file for details
# Disclaimer
This project is not affiliated with, endorsed by, or officially associated with Google or the Chromium project. Chromium is a trademark of Google LLC.
