# Fit Check

Which application should this site use? Fit Check compares applications feature by feature, one category at a time (YMS, WMS, TMS…), prices them for a typical site, and runs **fit checks**: mark what a site needs, and it recommends the application (or combination) that fits, with the reasons.

It runs on your own PC, in your browser. There's no account or sign-in, and your data stays on your machine.

## Getting started

1. **Unzip** `FitCheck-<version>-win-x64.zip` to a folder of your own, for example `Documents\FitCheck`. Don't run it from inside the zip.
2. **Double-click `FitCheck.exe`.** Your browser opens Fit Check at `http://localhost:5220`. A small console window stays open while the app runs; closing it stops Fit Check.
3. Click **User guide** at the top of any page for help.

**"Windows protected your PC"?** The app isn't code-signed, so Windows SmartScreen warns about it the first time. Click **More info → Run anyway**.

**Your data** is saved in `%LOCALAPPDATA%\FitCheck\fitcheck.db`, not in the app folder, so a new version can replace the app folder and your data carries over. If the zip includes `starter-data.db`, Fit Check starts from it the first time it runs on a PC with no data yet. To back up, close Fit Check and copy the `.db` file.

Requirements: Windows 10 or 11 (64-bit) and a modern browser.

## For developers

- .NET 10, Blazor Server, EF Core + SQLite. The solution is `FitCheck.slnx`.
- Run: `dotnet run --project src/FitCheckApp.Web --launch-profile http` from this folder.
- Test: `dotnet test`.
- Package: `./publish.ps1` runs the tests and writes `artifacts/FitCheck-<version>-win-x64.zip`, including `artifacts/starter-data.db` when present (`-NoStarterData` leaves it out). `artifacts/` is not in git, so the starter data never is. Raise `<Version>` in `src/FitCheckApp.Web/FitCheckApp.Web.csproj` for each release.
- Fit Check began as a copy of the Capabilities section of Roadmapper; the two are now separate code and separate databases.
- How everything works: [docs/USER_GUIDE.md](docs/USER_GUIDE.md).
