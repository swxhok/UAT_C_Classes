# BrowserStack Percy Visual Testing Trial (`UAT_Percy.VisualTests`)

This project is designed to give you hands-on experience with **BrowserStack Percy** (visual regression testing) using **Playwright + MSTest v4 (.NET 10)** against `https://www.saucedemo.com/`.

---

## What You Will Experience
1. **Full-Page Visual Snapshots** (Login page, Products catalog, Cart page, Checkout page).
2. **Interactive UI State Snapshots** (invalid login error banner appearing & dismissed).
3. **Responsive Multi-Width Snapshots** (`375px` mobile, `768px` tablet, `1280px` desktop).
4. **Scoped Component Snapshots** (`scope` CSS selector capturing only the product grid or cart header).
5. **Dynamic Content Masking (`percyCSS`)** (hiding volatile prices/badges and freezing CSS animations).
6. **Simulated Visual Regression Diffs** (`$env:SIMULATE_VISUAL_CHANGE = "true"` injects realistic UI bugs so you can test Percy's side-by-side diff viewer, approval workflow, and "Request Changes" UI!).

---

## Step-by-Step Trial Guide

### 1. Get Your Percy Project Token
1. Sign in to [percy.io](https://percy.io) (or your BrowserStack Percy dashboard) and create a **Web** project (e.g., `UAT-Percy-Trial`).
2. Copy the **`PERCY_TOKEN`** shown on the project setup screen.

### 2. Set Your Token in PowerShell (Never Commit to Git)
```powershell
$env:PERCY_TOKEN = "web_your_token_here"
```

### 3. Run 1 — Capture Your Clean Baseline
From the `UAT_C_Classes` root folder, run the helper script:
```powershell
.\UAT_Percy.VisualTests\run-percy.ps1
```
- Open the Percy build URL printed in the terminal.
- Review all captured snapshots across mobile (`375px`), tablet (`768px`), and desktop (`1280px`), and **Approve** them as your baseline!

### 4. Run 2 — Trigger Real Visual Diffs (Simulated UI Bug)
Run the helper script with `-SimulateBug`:
```powershell
.\UAT_Percy.VisualTests\run-percy.ps1 -SimulateBug
```
- Open the new Percy build URL.
- Notice how **MSTest still passes** (functional tests don't notice CSS/color/layout bugs!), while **Percy catches and highlights every visual change** (button color change, heading style shift, and modified product price), while snapshot `04` stays clean thanks to `percyCSS`.
- Other handy switches: `-DryRun` (test locally without a token) and `-Rebuild` (rebuild before running after C# edits).

### 5. Running Normally Without Percy CLI
You can also run `dotnet test UAT_Percy.VisualTests\UAT_Percy.VisualTests.csproj` (or run from Visual Studio Test Explorer) without `percy exec`—Percy automatically logs `Percy is not running, disabling snapshots` and all functional assertions still pass!

---

## Percy Evaluation Checklist (What to Assess)
- **Visual diff quality:** Does Percy catch subtle CSS/color/spacing regressions without noisy false positives?
- **Responsive & cross-browser coverage:** Compare how a single snapshot renders across `375px`, `768px`, `1280px` and Chrome/Firefox/Edge/Safari in Percy's cloud.
- **Handling dynamic data:** Test how `percyCSS` in `.percy.yml` and per-snapshot options mask dynamic values (timestamps, prices, ads).
- **Review workflow:** Assess the Approve / Request Changes UX and how well it fits pull-request reviews in GitHub / Azure DevOps.
- **Snapshot usage & speed:** Check how many snapshots each build consumes against your plan quota and how fast Percy renders builds.

