Windows Hosting Notes

- Purpose: Document Windows-only requirements and rationale for platform-specific dependencies in SoloManager after migrating to .NET 6.

- Windows-only rationale
  - System.Drawing.Common: pinned to 6.0.x and supported only on Windows. GDI+ dependency makes non‑Windows runtimes unsupported. Image processing using System.Drawing APIs must run on Windows hosts only.
  - PDF generation: Rotativa/wkhtmltopdf requires the wkhtmltopdf binary. CI/CD and servers must include the binary on PATH or under `Rogue.Web/wwwroot/Rotativa/`.
  - Serilog file logging: writes under `Logs/` in application directories. Ensure service account has write permissions to app folders.

- Operational checklist
  - Validate `dotnet --info` shows .NET 6 runtime installed on target Windows servers.
  - Verify wkhtmltopdf is present: `wkhtmltopdf --version` (or bundled under Web’s `wwwroot/Rotativa/`).
  - Confirm `Logs/` directory is writable for both API and Web; rotate/collect with your log forwarder.
  - If moving to non‑Windows in future, replace System.Drawing usages with cross‑platform libraries (e.g., ImageSharp/SkiaSharp) and adopt a wkhtmltopdf alternative.

Last updated: 2025-09-26 (Instance‑3)
