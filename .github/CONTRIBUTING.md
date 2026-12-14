# Contributing to Textida

Bug reports, feature requests and pull requests are welcome. Questions can go to dev@nks-hub.cz.

## Reporting a bug

Use the bug report form in [Issues](https://github.com/nks-hub/textida/issues/new/choose). Help → About shows the version, and its Copy information button copies the version, operating system and architecture. Add the package you installed and the steps that show the problem. Remove personal data from files, screenshots and logs before you attach them.

Security problems do not belong in public issues; see [SECURITY.md](SECURITY.md).

## Building and testing

The .NET SDK version is pinned in `global.json` (10.0.403).

```bash
dotnet build NksHub.Textida.sln
dotnet test NksHub.Textida.sln --filter "Category!=Perf"
```

Performance tests, NativeAOT publishing and the platform packages are described in the [Development section of the README](../README.md#development).

## Pull requests

- Keep one change per pull request. For a larger feature, open an issue first so the approach can be agreed before you write it.
- Commit messages follow Conventional Commits on one line, as in the existing history: `feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`.
- Add or update tests for the behaviour you change, and run the tests above before you open the pull request.
- The user interface is translated into English, Czech, Slovak, German and Simplified Chinese (`src/NksHub.Textida.App/Strings/` and `src/NksHub.Textida.Workbench/Resources/strings.*.json`). A new key has to be in every language file; `LocalizationTests` fails otherwise. If you cannot translate a text, use English and say so in the pull request.
- For a change in the user interface, attach a screenshot of the running editor with a sample document.
- Do not add code, resources or files taken from PSPad. `dotnet run tools/CheckCleanRoom.cs` fails when a tracked file matches a file of the PSPad distribution, and the release build runs it.

## License

Textida is released under the [MIT License](../LICENSE). By contributing, you agree that your contribution is licensed under the same terms.
