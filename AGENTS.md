# Code style

- Use semantic Rename Symbol tools (IDE, language server, or Roslyn Renamer) for code-symbol renames whenever available. Do not replace them with custom textual search-and-replace scripts. Review the resulting diff and update related filenames and documentation separately.
- Add new code-style rules only to automatic formatter or analyzer configuration, not as manual agent instructions. If the current tools cannot enforce a requested rule, report that limitation to the user.
- Explicitly requested semantic readability exception: keep related names consistent with their source values and units (e.g. elapsedSeconds -> elapsedMinutes, minutePercent -> minuteFraction). Extract repeated calculations into meaningfully named local variables when that improves readability. Current analyzers cannot enforce these semantic choices.
- Mark deferred work, unsupported cases, and unresolved questions with comments beginning with `// [todo]`.
- Put each class, struct, and enum in a separate file; group related types in folders.
- Leave a blank line between methods and between type declarations.
- Keep auto-properties on one line with their declaration, e.g. `public double Value { get; set; }`.
- Put every enum member on a separate line.
- After changing C# code, run `./format.ps1`, then `./format.ps1 -Check`, and resolve all reported violations. Use CSharpier as the sole formatter. Reading `.editorconfig` is only necessary when changing formatting rules or investigating formatter behavior.
- Write code comments, XML documentation, and project documentation in English. Chat responses may remain in Russian.
- Explicitly requested naming rule: name object dependencies, their fields, properties, constructor parameters, and locals after their concrete types (e.g. BankRecoveryService -> bankRecoveryService / _bankRecoveryService). Keep semantic names for scalar values, collections, and multiple objects of the same type when a type-derived name would obscure their role. Report cases where following this rule would be inappropriate. Current formatter and analyzers cannot enforce semantic type-derived naming.
