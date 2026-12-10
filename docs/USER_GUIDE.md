# Fit Check user guide

Fit Check answers one question: **which application should this site use?** You describe what a site needs, and Fit Check scores every application from the ratings you've made, recommends one (or a combination), and shows what each would cost.

## Contents

1. [Getting started](#1-getting-started)
2. [Comparisons](#2-comparisons)
3. [Applications](#3-applications)
4. [Cost of adoption](#4-cost-of-adoption)
5. [Fit check: which application for this site?](#5-fit-check-which-application-for-this-site)
6. [Your data](#6-your-data)
7. [FAQ and troubleshooting](#7-faq-and-troubleshooting)

## 1. Getting started

Double-click **FitCheck.exe**. Your browser opens Fit Check at `http://localhost:5220`. A small console window stays open while the app runs; closing it stops Fit Check.

The first page lists the **comparisons**, one per application category (YMS, WMS, TMS…), with how many features and applications each has and how much is rated. Open one to work on it. The usual order is:

1. **Features & applications**: the features a category is compared on, and the applications compared.
2. **Comparison matrix**: rate each application on each feature.
3. **Cost**: describe a typical site and enter each application's prices.
4. **Fit check**: set the standard application, then run a fit check for a site.

## 2. Comparisons

A comparison has five tabs: Comparison matrix, Fit check, Heat map, Cost, and Features & applications.

**Features & applications** (set up first):

- **Features:** the capabilities this category is compared on, in the order they're shown. Add one by typing its name; **Edit** renames it or adds a description (what counts as having it); **↑ ↓** reorder; **Delete** removes it and its ratings.
- **Compared applications:** every application of the category is included automatically. **+ New *category* application** adds one. **Add** brings in applications from other categories that cover some of the same ground (a WMS with yard features); **Remove** takes an added one out again (its ratings are kept for if it comes back). Candidates you're only considering: give them status **Evaluating**.
- **Show retired applications** includes retired ones, which are otherwise hidden.

Click an application's name anywhere on a comparison to edit it.

Each cell has **two ratings**, set together by clicking it on the comparison matrix:

| Rating | Values | Used by |
|---|---|---|
| Has it? | ✓ Yes, ◐ Partial, ✗ No (or not rated) | The comparison matrix and fit checks |
| Strength | None, Low, Medium, High (or not rated) | The heat map, and breaking exact ties in fit checks |
| Note | Free text, e.g. "through an add-on module" | Hover text, Excel comments |

**No** means no strength: choosing it sets strength to None, and a higher strength can't be saved with it.

**Comparison matrix:** features down the side, applications across (the category's own first, then added ones, each alphabetically). Each cell shows ✓ / ◐ / ✗ shaded by strength, with a dot when there's a note. **Have it** counts the applications with a Yes (+ partials). **Gap**: no application has the feature fully. **Overlap**: two or more do. The **Coverage** row shows each application's Yes count and how much of it is rated. **Only gaps** filters to the gaps. Once anything is priced, **Monthly**, **One-time** and **First year** rows appear under Coverage, with a **Cost for** picker. The standard application is marked **★ Standard**.

**Compare just some applications:** tick the box above two or more applications' names and click **Compare**. The matrix, heat map, cost tab and Excel export then show only those. **Show all applications** goes back. The selection is in the page address, so you can bookmark it.

**Heat map:** applications down the side and features along the bottom, colored by strength (None grey, Low yellow, Medium orange, High red; not rated is white and hatched). **Features down the side** swaps them. **Download SVG** saves a picture you can insert straight into PowerPoint; **Print** prints the page.

**Export to Excel** writes a workbook with a **Comparison** sheet (Yes/Partial/No, coverage, gaps and overlaps) and a **Heat map** sheet (colored strengths), with notes as cell comments. Once anything is priced it adds a **Cost** sheet: every price costed for the selected site profile, and each application's monthly, one-time and first-year totals.

## 3. Applications

**Applications** (top bar) lists every application with its category, vendor and status. **Find** searches names and vendors; the category picker narrows the list. **+ Add application** and **Edit** open the same form:

| Field | Meaning |
|---|---|
| Name | Unique across the app |
| Category | The comparison it belongs to |
| Status | Planned, Active, Retiring, Retired or Evaluating (a candidate being considered). Retired applications are left out of comparisons unless you ask for them. When two applications tie exactly in a fit check, an Active one wins over an Evaluating one. |
| Vendor, Web address, Description | For reference; the address shows as **↗** in the list |

**Delete** removes an application with its ratings and prices (the form says how many first). A fit check that had chosen it keeps its answer but loses that choice; if it was a comparison's standard, the comparison has no standard until you pick another.

Changing an application's category moves it to that comparison. Its ratings are kept, since they belong to the features.

## 4. Cost of adoption

Solutions are adopted one site at a time, so the **Cost** tab answers *"what would this cost a site like ours, per month?"*. Vendors price differently (per user, per dock door, per site, per transaction), so you enter each price **the way it's quoted**, and describe a typical site once; Fit Check works out comparable figures.

**Site profiles** describe a typical site: e.g. "Small DC: 15 users, 12 dock doors, 2,000 transactions a month". Sizes: users, licenses, dock doors, trailer / asset parking spots, gates, lanes per gate, jockey units (yard trucks), buildings (for campus operations) and transactions per month. Leave a size blank if you don't know it, or if nothing is priced by it: a size only matters when some application has a price per that unit.

**Lanes per gate** counts entry and exit lanes together: one gate with one entry and one exit lane is 1 gate with 2 lanes per gate. A per-lane price is costed for gates × lanes per gate, so it needs both filled in.

**Add site profile** creates one; the first becomes the **default** (used when you open the comparison; change it in **Edit profile**). Pick a profile in **Costed for** to see every number for that size of site. **Try your own site…** lets you type a site's sizes and see the result without saving anything (**Save as a site profile** keeps it).

**Prices**: each application has a card on the Cost tab; **Add price** adds one line of its quote, and clicking a line edits or deletes it:

| Field | Meaning |
|---|---|
| Name | e.g. Subscription, Implementation, Hardware, Training |
| Priced | Flat, Per site, Per user, Per license, Per dock door, Per trailer / asset spot, Per gate, Per gate lane, Per jockey unit, Per building, Per transaction, or per another unit you name (e.g. kiosk) |
| Price, How often | The unit price; Monthly, Annual or One-time. Per-transaction prices are monthly (× transactions per month). |
| Minimum | Optional: the least the line costs per period (e.g. $500 a month) |
| How many | Optional: a fixed quantity from the quote, used instead of the site profile's (required for "another unit") |
| Source, As of, Note | Quote, List price or Estimate; the date of the price; anything else (term, discounts) |

**What's worked out**, for the selected site: **Monthly** (monthly prices plus annual ones ÷ 12), **One-time** and **First year** (12 months + one-time), plus monthly cost **per user** and **per dock door**. Flat and per-site prices count once. The table ranks the applications cheapest first; the cheapest fully costed one is marked **Lowest monthly**.

If a price is per something the site profile doesn't size (e.g. per dock door, with no dock doors in the profile), it can't be costed: the application is marked **Incomplete**, its totals show "≥" (they leave that price out), and the hover text says which size is missing. An application with no prices shows **Not priced**; neither ever counts as $0.

## 5. Fit check: which application for this site?

A **fit check** answers *"which of these applications should this site use?"* from the ratings on the comparison matrix. You say how much the site needs each feature; Fit Check scores every application and points to one, with the reasons.

**The standard:** on the **Fit check** tab, pick the comparison's **Standard** (e.g. OpenDock for YMS) and how many points better (out of 100) another application must fit before the answer moves off it (10 by default), then **Save**. Without a standard, the best fit simply wins.

**Making a fit check:** click **+ New fit check**. Type the **Customer** (it suggests customers used before, and fills in the name until you change it), and pick the site profile to cost for in **Cost for**. Then mark each feature:

| Importance | Meaning | Weight |
|---|---|---|
| Must have | The site can't do without it. An application that doesn't fully have it (Yes) is ruled out. | 3 |
| Important | Counts a lot. | 3 |
| Nice to have | Counts a little. | 1 |
| Not needed | Ignored (the default). | 0 |

Each application earns its rating on each needed feature (Yes 1, Partial ½, No or not rated 0) times the weight. Its **fit score** is that total out of the most possible, from 0 to 100. **Copy needs from…** starts from another fit check's needs; **Clear all** starts again.

**How the answer is decided** (the card on the right updates with every click):

1. An application must have **every must-have** fully to qualify. Partial, No and not rated all rule it out, and the ranking says which must-have it misses.
2. If the **standard** qualifies, it's the answer unless another qualifying application scores at least the margin more: **Use OpenDock, the standard**.
3. Otherwise the best-scoring qualifying application: **Use Kaleris instead of OpenDock**, with the must-haves the standard misses, or the features where the winner is better.
4. Applications within 3 points of each other count as tied; the cheaper one (for the selected site profile) wins. Exact ties then go to stronger ratings, then to an application already in use (Active) over one being evaluated.
5. If nothing has every must-have: **No application meets every must-have**, with the closest and what it lacks. Relax a must-have to Important, or check the ratings.

**Allowing a combination:** tick **Allow a combination of applications** at the top of the answer card when the site could run more than one tool. When one application has every must-have, the answer is still that one application. When none does, the answer is the **fewest applications (up to 3) that have every must-have between them**, e.g. **Use OpenDock + Loadproof together**:

- Of the sets that size, the best **combined fit score** wins. The combined score counts each needed feature at the best rating among the set.
- A set that includes the **standard** is kept unless another set scores at least the margin more.
- Sets within 3 points of each other count as tied; the cheaper one wins (their monthly costs added together).
- The card lists each application in the set, with the features it's relied on for (must-haves in bold). The first one is the **lead**: the standard when it's in the set, else the best fit alone.
- If even 3 applications can't cover every must-have, or no application fully has one of them, the answer says so and names that must-have.

A yellow note lists applications that aren't rated on some of the needed features: those count as missing, so rate them on the matrix for a fair answer.

**Going another way:** **Choose a different application…** records the application actually chosen and why (a reason is required). It shows as **chosen** in the ranking and in the list.

**Save** keeps the fit check with the answer it gives. The **Fit check** tab lists them with today's answer, flagging **Answer changed since it was saved** when ratings, features or the standard have changed since. **Copy** starts a new one with the same needs and customer (for a similar site); **Delete** removes one. **Print** prints the answer, the ranking and the needed features on one page.

## 6. Your data

Your data is saved in `%LOCALAPPDATA%\FitCheck\fitcheck.db`, not in the app folder. So when a new version comes out, replace the app folder with the new one and your data carries over.

**Starter data:** a copy of Fit Check may come with a `starter-data.db` beside `FitCheck.exe`. The first time it runs on a PC with no Fit Check data yet, it starts from that file. After that, the file isn't used again.

**Back up** by closing Fit Check and copying `fitcheck.db`. To move to a new PC, copy it to the same folder there before starting Fit Check.

## 7. FAQ and troubleshooting

**"Windows protected your PC"?** The app isn't code-signed, so Windows SmartScreen warns about it the first time. Click **More info → Run anyway**.

**Double-clicking FitCheck.exe again** while it's running just reopens it in your browser. If port 5220 is used by another program, Fit Check picks a free port; the console window shows the address.

**An application shows "Incomplete" on cost.** One of its prices is per something the selected site profile doesn't size, e.g. per dock door when the profile has no dock doors. Hover it to see which; fill that size in with **Edit profile** (or **Try your own site…**), or give the price its own **How many**.

**The fit check answer looks wrong.** Check the yellow note for applications that aren't rated on needed features (they count as missing), and the ranking's Must-haves column for what rules each application out. A must-have needs a full **Yes**; Partial isn't enough.

**"Answer changed since it was saved".** Ratings, features or the standard changed after the fit check was saved. Open it to see today's answer, and **Save** to keep it.
