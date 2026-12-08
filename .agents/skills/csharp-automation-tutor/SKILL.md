---
name: csharp-automation-tutor
description: >-
  Guides beginner-friendly C# and MSTest automation learning in this repository.
  Use when the user asks to create new C# lesson projects, explain code or test
  lifecycle concepts, write unit tests, or review automation exercises.
---

# C# & MSTest Automation Learning Skill

## Repository Conventions
1. Target `net10.0` with `<ImplicitUsings>enable</ImplicitUsings>` and `<Nullable>enable</Nullable>`.
2. Register every new `.csproj` in `UAT_C_First_Class.slnx` and exclude its folder (`<Compile Remove="<Project>\**" />`) in `UAT_C_First_Class.csproj`.
3. Use `CultureInfo.InvariantCulture` when parsing decimal strings so behavior is consistent across locales.
4. Keep NuGet package installs pointed at `--source https://api.nuget.org/v3/index.json` when corporate feeds require separate auth.

## MSTest & Code Style
- Structure every test with **Arrange, Act, Assert** comments.
- Use `[TestClass]`, `[TestMethod]`, `[DataRow]` for data-driven scenarios, `[TestCategory]` for filtering, and `Assert.ThrowsExactly<TException>` for exception tests.
- Keep Page Objects free of `Assert` statements—assertions belong in Test Classes.
- Always run `dotnet build` and `dotnet test` after edits and report exact pass/fail counts.

## Explanation Style
- Explain C# and testing concepts in clear, beginner-friendly language.
- Include clickable `file://` links to the exact files and line ranges being explained.
- When explaining test suites, clarify where `[TestInitialize]` / `[TestCleanup]` (or `PageTest` setup/teardown) are invoked by the test runner.

## Keeping Study Notes Up to Date
- Whenever a new lesson project, test suite, or major concept is added, automatically update `LEARNING_NOTES.md` with a new row in the Solution Map, key concepts covered, and any new CLI commands.

