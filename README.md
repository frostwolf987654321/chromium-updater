# chromium updater
Updates chromium to the latest snapshot version for Windows
# description
If you downloaded Chromium from https://www.chromium.org/getting-involved/download-chromium/#not-as-easy-steps , or from https://www.chromium.org/getting-involved/download-chromium/#easy-point-and-click-for-latest-build , those builds dont have auto update feature. This project aims to update and open latest chromium snapshot version with one click.
# installing
Download latest release from releases page (https://github.com/frostwolf987654321/chromium-updater/releases)
# compile the project
* download and install Microsoft .NET SDK 10.0.405 (installing latest .net sdk is not a problem check extra note, (https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
* download project files (https://github.com/frostwolf987654321/chromium-updater/archive/refs/heads/main.zip)
* extract files
* open powershell and add nuget (package manager for the .NET) "dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org"
* open powershell in the extracted folder. example: ("cd "$env:USERPROFILE\Downloads\chromium-autoupdate-main")
* in powershell, type: "dotnet publish -c Release"
* executable file should be "...bin\Release\net10.0\win-x64\publish\ > here < "
* Extra note: To ensure that the generated hash checksums match those published in the releases, use .NET SDK version 10.0.405.
Please note that publishing as a single-file executable (<PublishSingleFile>true</PublishSingleFile>) may result in different hash checksums depending on the build environment, such as the machine or file path used during compilation.
# help
* check logs for error C:\Users\%USERPROFILE%\AppData\Local\ChromiumSnap\update.log
# License
This project is licensed under the GNU General Public License v3.0 see the LICENSE.md file for details
# Disclaimer
This project is not affiliated with, endorsed by, or officially associated with Google or the Chromium project. Chromium is a trademark of Google LLC.
