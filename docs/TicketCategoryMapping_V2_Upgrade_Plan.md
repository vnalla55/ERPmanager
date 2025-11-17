# Ticket Category Mapping – V2 Upgrade Plan (Applied)

Owner: Internal
Target Framework: netcoreapp3.1
Date: Applied

## Goals

- Make V2 the primary Ticket Category Mapping page with a modern toolbar/pills.
- Implement Option C expand/collapse (click row/name; no chevrons).
- Add rows-per-page selector (10 / 50 / 100 / 500).
- Keep Assign Category logic unchanged.
- Remove "/V2*" endpoints by adding non-V2 aliases and switching all usages.
- Keep legacy view as a backup copy.
- Apply safe UI upgrades: Bootstrap 4.6.2 and Font Awesome 5.15.4.

## Scope

- Rogue.Web only; no Rogue.API changes.
- No framework upgrade; Kendo/jQuery unchanged.

## Summary of Changes

1) UI/UX (V2 page)
- Pills + search + right-aligned Refresh/Export (as screenshot).
- Kendo pager pageSizes [10, 50, 100, 500].
- Option C: click master row or item name to toggle details; chevrons hidden.

2) Endpoints
- Added aliases (Items, Codes, Counts, Categories, Customers, Assign).
- Switched V2 view and AddItem to aliases.
- Renamed V2* methods to aliases; no V2* endpoints left.

3) Make V2 default
- Controller Index() now returns View("V2"); V2() redirects to Index().
- Legacy Index.cshtml copied to Views/TicketCategoryMapping/LegacyBackup/Index.Legacy.cshtml.

4) Global UI libs
- Bootstrap upgraded to 4.6.2 (wwwroot/css & wwwroot/js).
- Font Awesome upgraded to 5.15.4 (css + webfonts in wwwroot/css/fonts).

## File-by-File

- Views/Shared/_Layout.cshtml
  - fontawesome-5.10.2.css → fontawesome-5.15.4.css
  - Add asp-append-version to bootstrap.min.css

- Controllers/TicketCategoryMappingController.cs
  - Index() → return View("V2")
  - V2() → RedirectToAction("Index")
  - V2Items→Items, V2Codes→Codes, V2Counts→Counts, V2Customers→Customers, V2Categories→Categories, V2Assign→Assign
  - Kept GetCustomersItemName

- Views/TicketCategoryMapping/V2.cshtml
  - Endpoint URLs: /V2* → aliases (/Items, /Codes, /Counts, /Categories, /Assign)
  - Kendo pageable.pageSizes: [10, 50, 100, 500]
  - Remove Kendo toolbar (no duplicate refresh)
  - Add right-aligned buttons: #refreshBtn, #exportBtn
  - Add Option C script handlers; hide .expand-icon

- Views/Item/AddItem.cshtml
  - /V2Categories → /Categories
  - /V2Items → /Items
  - /V2Assign → /Assign

- Views/TicketCategoryMapping/LegacyBackup/Index.Legacy.cshtml
  - Copied from Views/TicketCategoryMapping/Index.cshtml

- Static assets
  - bootstrap.min.css/.js replaced with 4.6.2
  - fontawesome-5.15.4.css + webfonts added under wwwroot/css/fonts

## Validation

- Build succeeds (0 errors; warnings due to 3.1 EOL and some packages).
- DB connectivity validated via config MCP SQL Server connection (SELECT TOP 1 GETDATE()).

## Rollback

- Revert controller Index() to return legacy View(); revert V2() to View().
- Rename alias methods back to V2* and switch URLs back in V2.cshtml/AddItem.cshtml.
- Restore previous FA 5.10.2 and Bootstrap files and _Layout reference.

