# ZamZam Academy
# Decision Register
Version: 2.0
Status: Active

---

# Purpose

This document records all significant product, design, engineering, and implementation decisions made throughout the project.

Its purpose is to preserve context, avoid repeated discussions, and ensure future contributors understand why decisions were made.

Every approved decision receives a unique identifier.

Other documentation should reference these identifiers instead of repeating the rationale.

---

# Decision Format

Every decision must use the following format.

---

Decision ID

Category

Status

Date

Owner

Reason

Decision

Alternatives Considered

Affected Documents

Affected Components

Affected Pages

Implementation Notes

---

Status Values

Proposed

Approved

Implemented

Deprecated

Superseded

Rejected

---

# PRODUCT DECISIONS

---

## PD-001

Status

Approved

Title

Website Positioning

Reason

The academy should be positioned as a premium online education institution rather than a tutor marketplace.

Decision

The website will communicate professionalism, trust, structured learning, and educational excellence.

Affected Documents

PRODUCT.md

BRAND.md

VISUAL_LANGUAGE.md

---

## PD-002

Status

Approved

Title

Primary Conversion Goal

Decision

The primary conversion goal is enrollment.

All CTAs ultimately guide users toward the enrollment flow or meaningful contact.

Affected Pages

Entire Website

---

# DESIGN DECISIONS

---

## DD-001

Status

Approved

Title

Global UI Scale

Reason

The original implementation appeared oversized on both desktop and mobile.

Decision

Reduce the global visual scale by approximately 10–15% while maintaining accessibility.

Affected Documents

VISUAL_LANGUAGE.md

DESIGN_SYSTEM.md

PAGES.md

---

## DD-002

Status

Approved

Title

Hero Background Refinement

Decision

Reduce dot density.

Remove harsh white glare.

Introduce subtle geometric textures.

Preserve simplicity.

---

## DD-003

Status

Approved

Title

Navigation Consistency

Decision

Every page must use the same Navbar component with identical height, spacing, behaviour, and CTA placement.

---

## DD-004

Status

Approved

Title

Single Card Family

Decision

All cards inherit from one shared visual system.

Page-specific card styles are prohibited.

---

## DD-005

Status

Approved

Title

Premium Visual Direction

Decision

Premium quality is achieved through consistency, restraint, spacing, typography, and hierarchy—not decorative effects.

---

## DD-006

Status

Implemented

Title

Premium Color System

Reason

The documented palette (BRAND.md / DESIGN_SYSTEM.md §4) names the brand colors but defined no hex values, and the implementation had drifted: pure White instead of Warm Ivory, a Cyan that is not part of the documented palette, and no Emerald token.

Decision

Canonical hex values for the approved 7-color palette:

- Deep Navy (Primary) #0A1628
- Royal Blue (Secondary) #1E40AF
- Brand Amber (Accent) #F0A82E
- Emerald Green (Success) #0F9D6E
- Warm Ivory (Surface) #FBF8F1
- White (Neutral) #FFFFFF
- Charcoal (Text) #1A2B3C

The undocumented Cyan is retired and folded into Royal Blue. Warm Ivory becomes the default content-surface via the `--bg` token. Emerald is added as the canonical success token.

Alternatives Considered

Keeping the existing electric blue and Cyan and only adding the two missing tokens (rejected — leaves an undocumented brand color in place).

Affected Documents

BRAND.md, DESIGN_SYSTEM.md

Affected Components

Global color tokens (wwwroot/app.css `:root`)

Implementation Notes

Token-layer only. `:root` token definitions and aliases were updated; component rules were not edited. Broader adoption of Warm Ivory surfaces and migration of remaining hardcoded color literals are deferred to later EPIC 5 sprints.

---

## DD-007

Status

Implemented

Title

Global Card Redesign

Reason

The site already unifies every card variant onto the shared `--ea-card-*` tokens (THEME FINALIZATION + Sprint 2B blocks), but after the Premium Color System (DD-006) the card hover tokens were stale — they still used the retired electric-blue literal `rgba(26,58,245,…)`, so cards glowed electric-blue on hover while the rest of the UI used Royal Blue.

Decision

Refine the shared card tokens to a premium, palette-consistent elevation:

- Hover border accent uses Royal Blue, palette-linked via `rgba(var(--ea-electric-rgb),.40)`.
- Resting and hover shadows use restrained, neutral, gently layered depth (no colored glow), per VISUAL_LANGUAGE §12–13 and DD-005.
- Radius (18px), surfaces (White), and border remain unchanged.

Alternatives Considered

Re-styling each card variant individually (rejected — the family is already token-driven; a per-variant sweep would violate the minimal-change and single-card-family policies).

Affected Documents

DESIGN_SYSTEM.md, VISUAL_LANGUAGE.md

Affected Components

Global card tokens (wwwroot/app.css `:root` `--ea-card-*`)

Implementation Notes

Token-layer only. The entire unified card family inherits the change automatically; no component rules were edited.

---

## DD-008

Status

Implemented

Title

Premium Background Textures

Reason

Background textures (interior-hero dot fields, footer grid) were hardcoded and duplicated across several appended "finalization" blocks with no shared tokens, and were denser/stronger than the restrained treatment required by VISUAL_LANGUAGE §8 / §10 and DD-002.

Decision

Centralize the texture treatments into reusable `:root` tokens and refine them to a premium, low-opacity, palette-consistent spec:

- `--ea-texture-dot` / `--ea-texture-dot-size` / `--ea-texture-opacity` — the shared cool dot field (softer alpha, larger cell = lower density, lower layer opacity).
- `--ea-texture-grid` / `--ea-texture-grid-size` — the footer grid.

The existing dot-field and footer-grid rules now reference these tokens.

Alternatives Considered

Refining values in place without tokens (rejected — leaves duplicated literals); adding a new Islamic geometric motif (rejected for this sprint — introduces a new decorative pattern beyond scope).

Affected Documents

VISUAL_LANGUAGE.md, DESIGN_SYSTEM.md

Affected Components

Texture tokens (wwwroot/app.css `:root`), interior page heroes, form-legacy hero, site footer.

Implementation Notes

Token-layer refactor. The Home page hero cross-pattern is locked (CLAUDE.md Hero Section) and was intentionally left untouched. Broader palette cleanup of the many undocumented lighting-gradient colors (purple/orange/bright-yellow/cyan glows) remains outstanding and is not part of this sprint.

---

## DD-009

Status

Implemented

Title

Typography Refinement

Reason

Font families were hardcoded and duplicated across the base `body` and heading rules, headings had no consistent tracking, and premium text-rendering hints were missing. Global type sizing was already handled by DD-001 (Sprint 4.1 Global Scale).

Decision

Formalize the type system as tokens and apply premium base refinements:

- `--font-body`, `--font-heading` — the two brand typefaces (DM Sans / Plus Jakarta Sans).
- `--font-heading-spacing` (-0.02em) — consistent, restrained heading tracking applied to the base heading rule; component headings with explicit letter-spacing continue to override.
- `body` gains `-moz-osx-font-smoothing: grayscale` and `text-rendering: optimizeLegibility` for premium rendering.

Alternatives Considered

Building a full type-scale token set and refactoring every hardcoded size (rejected — sizing is already resolved by DD-001, and a full sweep would violate the minimal-change policy and risk layout shifts).

Affected Documents

DESIGN_SYSTEM.md, VISUAL_LANGUAGE.md

Affected Components

Typography tokens and base `body` / heading rules (wwwroot/app.css).

Implementation Notes

Font sizes, weights, and family declarations inside individual components were intentionally left unchanged. Scattered component-level `'Plus Jakarta Sans'` literals may be migrated to `--font-heading` in a future cleanup; not required for this sprint.

---

## DD-010

Status

Implemented

Title

Home Hero Premium Redesign (Hero-Lock Override)

Reason

ROADMAP Sprint 6.1 "Hero Premium Redesign" targets the Home hero, which CLAUDE.md locks ("Do not redesign it … unless explicitly instructed otherwise"). The hero lock outranks the ROADMAP in document precedence, so an explicit exception is required.

Decision

The hero lock is explicitly overridden for this scope only. The Home hero (`.zz-hero` in Components/Pages/Index.razor) receives a restrained, premium, on-brand redesign:

- Stronger display hierarchy: larger clamped title, tighter tracking, wider inner column.
- A restrained amber accent on the key phrase ("Quran & Arabic").
- A truthful trust strip (Government-licensed · Free trial lesson · Available 24/7) — reuses facts already stated in the eyebrow/sub; no fabricated metrics, per BRAND's no-misleading-claims rule.
- The hero dot texture now consumes the refined global texture tokens (DD-008) for site-wide consistency.
- Navy aesthetic, overlay, blob composition, CTA placement, and responsive behaviour preserved.

Alternatives Considered

Restrained polish only (rejected in favour of a fuller redesign); deferring as Blocked to honour the lock literally (rejected — the redesign was explicitly approved).

Affected Documents

VISUAL_LANGUAGE.md, PAGES.md, CLAUDE.md (hero-lock exception)

Affected Components

Components/Pages/Index.razor (`.zz-hero` markup + scoped styles)

Implementation Notes

Scope limited to the Home hero. Interior-page heroes, the navbar, and all other sections were left unchanged. This override applies to the Home hero only; the lock otherwise remains in force for future work unless separately approved.

---

## DD-011

Status

Implemented

Title

Home Featured Courses Cards

Reason

The home page presented its courses only as a numbered text list inside the intro column — not as cards — so Sprint 6.2 had no existing course cards to redesign.

Decision

Add a dedicated "Featured Courses" section to the home page and remove the numbered list from the intro (which keeps its lead paragraph and "Explore All Courses" CTA):

- Cards reuse the existing home `.zz-card` family (new `.zz-course` variant) and the existing `.zz-badge` icon, so no new card/badge style is introduced.
- Cards are semantic `<a href="/courses">` links (keyboard-accessible by default).
- The five real course names are kept; icons were added. No fabricated course metadata.
- The section is placed directly after the hero as a light surface, preserving the page's light/tint section rhythm.

Alternatives Considered

Restyling the list in place inside the narrow intro column (rejected — cramped); adding a section while keeping the redundant list (rejected — duplicate course listing).

Affected Documents

PAGES.md

Affected Components

Components/Pages/Index.razor (new Featured Courses section + `.zz-course` styles; intro list and its dead `.zz-course-list` styles removed).

Implementation Notes

Reuses the global `--ea-card-*` tokens via `.zz-card`. Responsive: 3 → 2 → 1 columns. The obsolete `coreCourses` array and `.zz-course-list` styles were deleted (no dead code).

---

## DD-012

Status

Implemented

Title

Home Testimonials Redesign

Reason

Sprint 6.3. The home testimonial cards were functional but visually plain. A premium refinement was wanted without changing the auto-scrolling marquee behaviour or fabricating rating data (the `Testimonial` record has Quote only — no rating).

Decision

Redesign the `.zz-review` card craft, reusing the `.zz-card` family and palette:

- Elegant leading typographic quote mark (rendered in the existing `--font-heading`; no new font introduced).
- Refined quote-text hierarchy (colour/size/line-height).
- A structured footer separated by a top divider; cards are flex-columns so footers align across the equal-height marquee items.
- Avatar gains a subtle amber ring.

No star ratings were added — the data has no rating and BRAND prohibits fabricated/exaggerated claims.

Alternatives Considered

Adding a 5-star rating row (rejected — no rating data; would be a fabricated claim).

Affected Documents

PAGES.md

Affected Components

Components/Pages/Index.razor (`.zz-review` markup + styles).

Implementation Notes

Marquee mechanism, data, and responsive width override (280px < 560px) preserved. Decorative quote mark is `aria-hidden`.

---

## DD-013

Status

Implemented

Title

Home Contact Section Polish

Reason

Sprint 6.4. The home contact form had an accessibility gap (labels not associated with inputs, no autocomplete), the form card lacked a title/hierarchy, and a contact-row radius used a magic number.

Decision

Restrained polish (no layout restructure):

- Accessibility: associate every label with its input via `for`/`id`; add `autocomplete` (name/email/tel).
- Hierarchy: add a compact form header ("Send us a message" + neutral, non-committal microcopy) with a divider, using `--font-heading` and heading tracking.
- Consistency: contact-row radius `14px` → `var(--radius)` (identical value; removes a magic number).

Alternatives Considered

Full contact-section redesign (out of scope — the sprint is "polish").

Affected Documents

PAGES.md, QA.md

Affected Components

Components/Pages/Index.razor (`.zz-form-card` markup + contact styles).

Implementation Notes

The teaser form remains non-binding (its button still routes to /contact); only markup semantics/attributes and presentational polish changed. Microcopy avoids specific response-time claims per BRAND.

---

## DD-014

Status

Implemented

Title

Course Card Redesign (Courses Page)

Reason

Sprint 7.1. The course-listing cards on the Courses page were built from heavy inline styles with inline `onmouseover/onmouseout` JS, used the retired Cyan and an undocumented blue (`rgba(16,96,255)`), and did not use the unified card family — violating the CSS rules (no inline styles / no magic numbers) and DD-006/DD-004.

Decision

Rebuild the course-listing card as a class-based `.course-card` family in a co-located `<style>` block (matching the Index.razor convention), on the shared design tokens:

- Card surface/border/radius/shadow + hover use the global `--ea-card-*` tokens (DD-007).
- Palette-consistent: Royal Blue (`--ea-electric`) and Deep Navy replace Cyan and the undocumented blue; no gradients on buttons (solid Royal Blue primary, ghost secondary).
- All inline styles and inline hover JS removed; hovers are pure CSS.
- Structure, content, actions (Trial / Enroll / See plans / WhatsApp), and navigation targets preserved.

Alternatives Considered

A light palette-only patch of the inline styles (rejected — leaves inline styles and inline JS in place, against the CSS rules).

Affected Documents

DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Pages/Courses.razor (course-listing card markup + new co-located styles).

Implementation Notes

The category cards (`.course-category-card`), the section wrapper, and the empty-state were left unchanged (out of scope). The existing global `.course-whatsapp-link` class is reused unchanged.

---

## DD-015

Status

Implemented

Title

Course Detail Polish (Courses Page)

Reason

Sprint 7.2. There is no separate course-detail route; the "course detail" experience is the selected-category listing view on /courses. Its chrome — section wrapper, header, and the empty-state — was still built from inline styles (magic-number radius, hardcoded font family), inconsistent with the page's `.studio-section-head` pattern and the design tokens.

Decision

Restrained polish (no redesign) of the course-detail chrome:

- The listing header reuses the existing `.studio-section-head` pattern (component reuse) instead of an inline-styled block.
- The section wrapper and empty-state move to `.course-detail-section` / `.course-empty` classes in the co-located style block, using `--ea-card-*`, `--font-heading`, and palette tokens.
- All inline styles in this area removed; content and behaviour unchanged.

Alternatives Considered

Leaving the chrome as-is and polishing only spacing (rejected — inline styles and a magic-number radius remained).

Affected Documents

DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Pages/Courses.razor (course-detail section header, wrapper, empty-state).

Implementation Notes

The hero, category switchboard, cards (DD-014), and CTA were left unchanged. Copy preserved verbatim.

---

## DD-016

Status

Implemented

Title

Teacher Cards Palette Alignment

Reason

Sprint 8.1. The public teacher card was structurally in the unified card family, but its rendered accents were off-palette: the avatar was being coloured indigo/purple by an admin styling rule (`.teacher-avatar` grouped with `.student-badge`/`.row-avatar`) bleeding onto the public page, and the "students taught" stat used the undocumented blue `#1060FF` with a cyan icon.

Decision

Bring the teacher card's distinctive elements onto the palette via a co-located `<style>` block scoped to `.public-teacher-card`:

- Avatar → Royal Blue → Deep Navy gradient with a Royal-Blue shadow, matching the course-card badge (DD-014) for cross-page consistency.
- Stat text and icon → Royal Blue.

The override is scoped to `.public-teacher-card .teacher-avatar` so the shared `.teacher-avatar` admin styling is unaffected.

Alternatives Considered

Editing the scattered app.css `.teacher-avatar` rules directly (rejected — `.teacher-avatar` is shared with admin avatars; editing risks unrelated admin regressions and touches 5+ layered `!important` rules).

Affected Documents

DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Pages/Teachers.razor (co-located teacher-card accent overrides).

Implementation Notes

Card surface/border/radius/shadow already resolve to the shared `--ea-card-*` tokens via the app.css finalization blocks and were left as-is. Markup and data unchanged. Specificity `(0,0,2,0)` + `!important` wins over the single-class admin `!important` rule.

---

## DD-017

Status

Implemented

Title

Expand Tutor Profiles

Reason

Sprint 8.2. Tutor profiles exposed only Name, Speciality, Country, Experience, and Students — too thin to help parents understand the tutors, which is the Teachers page's stated purpose.

Decision

Extend `TeacherProfile` with three fields — `Qualification`, `Languages`, `Bio` — and render them inline on the existing teacher card (bio line + an icon meta list for credential / languages / location+experience). Country and experience move into the meta list; the student count stays as the footer stat.

Illustrative content was written for the three sample tutors (e.g. "Ijazah in Hafs Recitation", "Arabic, English"); no ratings or unverifiable metrics were added.

Alternatives Considered

A fuller sectioned profile layout (larger redesign) and a minimal bio+languages only — the inline key-fields option was chosen for a compact, premium result matching the DD-016 card.

Affected Documents

PRODUCT.md, PAGES.md

Affected Components

Services/StaticMarketingData.cs (`TeacherProfile` record + data); Components/Pages/Teachers.razor (card markup + co-located styles).

Implementation Notes

Reads of `StaticMarketingData.Teachers` on the Home page (`.zz-tutor`) are positional and unaffected. Meta styles reuse palette tokens; icons are Royal Blue.

---

## DD-018

Status

Implemented

Title

Pricing Toggle (implements UX-003)

Reason

Sprint 9.1. Per UX-003, pricing should be separated into Quran & Islamic and Academic via a toggle while preserving the existing layout. The page previously stacked both blocks.

Decision

Add a segmented toggle (tablist) at the top of the packages section. `PricingTab` state (default "quran") gates the Quran & Arabic subscription block and the Academic hourly block behind `@if`; only the selected category renders. The shared free-trial note strip stays visible for both.

- Toggle styled with palette tokens (Royal Blue active state, pill radius, heading font).
- Each pricing block's existing layout/markup is unchanged — only visibility is toggled.

References UX-003.

Affected Documents

PAGES.md

Affected Components

Components/Pages/Pricing.razor (toggle markup, `@if` gating, `PricingTab` state, co-located toggle styles).

Implementation Notes

`#plans` deep-link scroll still works (the section always renders). Toggle uses `role="tablist"/tab"` with `aria-selected`.

---

## DD-019

Status

Implemented

Title

Pricing Polish

Reason

Sprint 9.2. The packages section's chrome (section header, block headers, block wrappers) used inline styles with a hardcoded font family and magic-number widths.

Decision

Convert the packages-section chrome to classes on the co-located style block, using `--font-heading` and palette tokens:

- `.pricing-section-head` / `.pricing-lead` for the section intro.
- `.pricing-block` / `.pricing-block--academic` for the two block wrappers.
- `.pricing-block-title` / `.pricing-block-sub` for each block's heading (hardcoded `'Plus Jakarta Sans'` → `--font-heading`).

Alternatives Considered

Also converting the shared interior hero and the functional `scroll-margin-top` (rejected — hero is shared/out of scope; the scroll offset is a functional single property).

Affected Documents

DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Pages/Pricing.razor (packages-section header, block headers, block wrappers + co-located styles).

Implementation Notes

The `.plan-row`, `.pricing-academic-card`, `.pricing-note-strip`, and toggle (DD-018) were left unchanged. Copy preserved verbatim.

---

## DD-020

Status

Implemented

Title

Enrollment Form Polish

Reason

Sprint 10.1. The enrollment form's fields were class-based but their labels were not associated with the inputs (accessibility gap — mandatory per DESIGN_SYSTEM §20), and the form-card chrome used the undocumented blue `#1060FF` and a hardcoded font family.

Decision

Polish the step-1 enrollment form:

- Accessibility: every `field-label` now has a `for` matched to an `id` on its `InputText`/`InputSelect` (12 fields), so labels are programmatically associated.
- Palette: the form-card top border and header icon move from `#1060FF` to `var(--ea-electric)`; the header font family moves to `var(--font-heading)`.

Alternatives Considered

Also converting the heavily inline-styled hero and step-2 course selector (deferred — larger scope; the sprint targets the form). Rewriting all page inline styles (out of scope).

Affected Documents

DESIGN_SYSTEM.md, PAGES.md, QA.md

Affected Components

Components/Pages/Enroll.razor (step-1 form-card chrome + field label/input association).

Implementation Notes

Blazor `InputText`/`InputSelect` forward the `id` attribute to the rendered element, so `for`/`id` association works. Validation, bindings, and multi-step flow unchanged.

OUTSTANDING (not in scope, flagged for a content/owner decision): the enrollment hero states "Join 15,000+ students" — a specific, unverified metric that conflicts with BRAND's no-exaggerated-claims rule. The step-2 course-type selector and the hero remain heavily inline-styled with undocumented colours (`#1060FF`, `#FFD100`).

---

## DD-021

Status

Implemented

Title

Global Navbar Premium Redesign (Transparent-over-Hero → Glass on Scroll)

Reason

EPIC 2 / Sprint 2 (Global Components). The shared navbar was a solid strip that visually cut the hero into two sections and consumed vertical space, pushing hero content too low. The intended design direction (modern premium SaaS: Stripe / Linear / Vercel / Framer) is a single navbar with two states — transparent and floating over the hero on load, transitioning into a glass sticky bar on scroll — so the hero reads as one immersive, full-bleed surface.

Decision

Rebuild the global navbar as one component with two visual states, via one authoritative appended CSS block, a small scroll-state script, and markup cleanup:

- **Default (over hero):** `position: fixed`, fully transparent — no background, border, or shadow. The navy hero begins at the very top of the viewport and flows seamlessly behind the logo, links, and CTA. The nav is out of flow, so hero content sits higher and the first screen is immersive.
- **Scrolled state:** after ~60px the existing `js/home-effects.js` handler adds `.is-scrolled` to the navbar and it smoothly fades into a semi-transparent Deep-Navy **glass** surface (`--zz-nav-glass`) with `backdrop-filter` blur, a subtle border, and a soft shadow. Scrolling back to the top removes the class and restores the transparent state. A solid-navy `@supports` fallback covers browsers without `backdrop-filter`.
- **Pages without a hero** (`.site-shell.no-hero`, e.g. `/Error`) render in the glass state from the start so white nav text stays legible; their main content gets top padding to clear the fixed bar.
- Hero clearance: interior hero classes get a top-padding bump so the overlaying nav never sits on the hero eyebrow/heading.
- **Single scroll system (important):** the project already shipped a nav scroll-state handler in `home-effects.js` ("transparent over hero → solid on scroll") that toggles `.site-nav.is-scrolled`, but no CSS reacted to it after the later navy-nav finalization blocks buried it. The redesign re-keys the glass state onto that existing `.is-scrolled` class (threshold raised 40→60px) rather than introducing a parallel system. `home-effects.js` is already wired to scroll/resize/load + a body MutationObserver, so it is robust to Blazor Server's circuit renders and SPA navigation.
- **Home-only override removed:** `Index.razor`'s inline `<style>` block (which is *global* CSS present only while Home is mounted) still carried a previous-iteration rule — `.site-nav { position: absolute !important; background: transparent !important }` plus an electric-blue "Academy" accent. Because a body `<style>` outranks head `app.css` at equal specificity, this pinned the Home navbar to `position: absolute`, so it scrolled away with the page (the glass state toggled but the bar was off-screen). Removed so Home uses the identical global fixed two-state navbar as every other page. Verified via Chrome DevTools Protocol: Home nav computes `position: fixed`, and after a 1200px scroll `getBoundingClientRect().top` stays `0` with `.is-scrolled` + glass applied.
- Refined brand lockup, nav-pill hover/active, amber underline reveal (was low-contrast Royal Blue), refined amber Enroll CTA, deep-navy mobile menu. All navbar inline styles removed from `MainLayout.razor`. Palette-locked: navy / amber / white.

Alternatives Considered

A sticky translucent-navy bar that is always opaque (rejected — it still cuts the hero into two sections and is not the requested transparent-over-hero direction); two separate navbar layouts for hero vs non-hero pages (rejected — one component with two states keeps a single global navbar, per DESIGN_SYSTEM §8); a second, parallel scroll handler on `body.nav-scrolled` in `site-nav.js` (built first, then rejected/reverted — it duplicated the existing `home-effects.js` `is-scrolled` mechanism and the two systems conflicted; consolidating onto the existing one is the correct reuse per DESIGN_SYSTEM §21).

Affected Documents

VISUAL_LANGUAGE.md, DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Layout/MainLayout.razor (navbar markup + `HasHero` shell flag), wwwroot/js/home-effects.js (existing nav `is-scrolled` handler; threshold 40→60px), wwwroot/app.css (Sprint 2 block + `:root` nav tokens), Components/App.razor (cache-bust app.css + both nav scripts → v9)

Implementation Notes

`site-nav.js` owns only the mobile toggle (the interim scroll handler was reverted). The two JS files were previously unversioned, so already-visited pages served stale copies and behaved inconsistently across the site; App.razor now versions `app.css`, `site-nav.js`, and `home-effects.js` together (v9) to force a consistent refresh. z-index kept below the floating WhatsApp button. Reduced-motion respected. This supersedes the earlier static-nav CSS comment and the interim sticky-navy approach.

---

## DD-022

Status

Implemented

Title

Global Footer Premium Redesign + Trust Bar

Reason

EPIC 2 / Sprint 2. The footer was defined across several layered blocks, its base surface used undocumented cyan/blue glows (later overridden), and it had no trust indicators — which the sprint explicitly requires and which BRAND §13 identifies as the academy's strongest conversion lever.

Decision

Refine the global footer to a premium, palette-consistent surface and add a truthful trust bar:

- Premium Deep-Navy gradient with a restrained Royal-Blue radial (retires the off-palette cyan glow) and an amber top border.
- A new trust bar (`.footer-trust`) above the link grid with three truthful indicators — Government-licensed academy · Qualified one-to-one tutors · Flexible timings, worldwide — reusing facts already stated on the site (DD-010, footer copy). No fabricated metrics.
- Refined heading typography (`--font-heading`), link/social hover (amber), and an amber Footer CTA consistent with the nav CTA.

Alternatives Considered

Adding student-count / rating badges to the trust bar (rejected — unverified metrics violate BRAND's no-exaggerated-claims rule).

Affected Documents

VISUAL_LANGUAGE.md, DESIGN_SYSTEM.md, PAGES.md

Affected Components

Components/Layout/MainLayout.razor (footer trust-bar markup), wwwroot/app.css (Sprint 2 block + `:root` footer tokens)

Implementation Notes

Footer grid, links, and routing preserved. Trust bar sits above the `::before` texture via the existing container z-index. Responsive: trust items wrap and shrink at ≤640px.

---

## DD-023

Status

Implemented

Title

Teachers Page — Tutor Roster Expansion & Card Redesign

Reason

EPIC 5 / Sprint 5 (Teachers Experience). The public Teachers page listed only 3 tutors (vs the ~10 required by ROADMAP/PAGES), and the profile-card styling in `app.css` still used the retired off-palette Cyan/undocumented blue (`#1060FF` / `#00B8CC`, retired by DD-006), duplicated across a layered block that the co-located overrides only partly patched.

Decision

Expand the roster to 10 illustrative tutors (majority Quran / Tajweed / Hifz / Arabic / Islamic Studies, plus the two existing academic tutors) and redesign the tutor cards into one authoritative, on-palette, compact premium card:

- `StaticMarketingData.TeacherProfile` gains a `Timezone` field (PAGES requires Country / Timezone); the roster grows from 3 → 10 entries. This is static marketing content, **not** the database — the admin tutor management and DB schema are untouched, per the sprint's constraints.
- The card is rebuilt in the co-located `<style>` block of `Teachers.razor` (the single source of truth for these cards) reusing the shared global `--ea-card-*` surface + hover-lift, and defining only a compact inner layout: navy→royal avatar with initial, name, royal-blue speciality pill, 3-line-clamped bio, an icon meta list (Qualification / Languages / Country · Timezone), and a footer (experience + students) with amber accents and a top divider. Palette-locked to navy / royal blue / amber.
- Responsive grid tuned for ~10 cards: 4 → 3 → 2 → 1 columns.
- The obsolete off-palette card block in `app.css` was **removed** (single implementation; no stacked duplicates).
- The Home "Meet our tutors" preview reads the same shared list and had no cap; a `.Take(3)` guard keeps it a 3-tutor preview (byte-identical to before) rather than rendering all 10.

Alternatives Considered

Making all 10 tutors Quran-only (rejected — the academy also offers academic tutoring, and the two existing academic tutors keep the Home preview and academic offering represented); keeping the layered app.css card rules and only patching colours (rejected — leaves duplicate/obsolete off-palette CSS, against the single-implementation directive); adding star ratings (rejected — unverified metric, BRAND).

Affected Documents

PAGES.md, PRODUCT.md, DESIGN_SYSTEM.md

Affected Components

Services/StaticMarketingData.cs (`TeacherProfile` + roster), Components/Pages/Teachers.razor (profiles markup + co-located card styles), Components/Pages/Index.razor (`.Take(3)` preview guard), wwwroot/app.css (removed obsolete teacher-card block), Components/App.razor (app.css cache-bust v9→v10).

Implementation Notes

Hero, hiring-process, and parent-safety sections were left unchanged (out of scope). Verified via Chrome DevTools Protocol on the live Blazor circuit: 10 cards, 4-column desktop grid collapsing to 1 column on mobile, avatar gradient royal-blue→navy (cyan gone), Home preview still 3 tutors (Hamza, Sarah, Omar). Student-count and experience figures remain illustrative, consistent with the accepted baseline (DD-016/017). The site-wide muted secondary-text colour (`--ea-steel`) used for the bio/footer is a pre-existing global contrast characteristic best addressed centrally in EPIC 9 (Accessibility).

---

## DD-024

Status

Implemented

Title

Courses — 3-Category Restore + Card Redesign + O/A Price Split

Reason

EPIC 4 (owner-directed re-touch, per UX-005). Courses returns to three browse categories, the switchboard and course cards are redesigned to a more premium standard, and O Level / A Level pricing is shown separately inside the O/A cards.

Decision

- `StaticCourseData.CourseCategories` restored to 3 keys — `Quran` ("Quran & Arabic"), `OLevel` ("O Level & A Level"), `Grade` ("Grade 1-8"). `CoursePageCourses` split back into 3 branches; O/A prices are two-segment `|`-delimited strings ("O Level · £12/hr|A Level · £15/hr").
- Category switchboard cards redesigned (co-located authoritative styles): navy→royal icon badge, heading, description, uppercase ages pill, hover lift, amber/royal top accent bar, and a clear royal active state.
- Course cards: the redundant "See plans" link is replaced with on-palette **emerald price chips** rendered by splitting `Price` on `|`, so O Level and A Level prices display as distinct chips (single chip for O-only subjects like Biology).

Affected Documents

PAGES.md, DESIGN_SYSTEM.md

Affected Components

Services/StaticCourseData.cs, Components/Pages/Courses.razor (markup + co-located styles). Courses.razor `@code` unchanged (iterates the dict generically; `EnrollUrl` maps non-Quran → `Academic`).

Implementation Notes

Verified via CDP: 3 category cards; O Level & A Level detail lists 7 courses; first card shows "O Level · £12/hr" + "A Level · £15/hr" chips. Reuses the shared `--ea-card-*` family.

---

## DD-025

Status

Implemented

Title

EPIC 6 — Pricing Recommended-Plan Highlight + Enrollment Redesign

Reason

EPIC 6. Pricing needed a clearer recommended plan and on-palette rows; the Enrollment page was heavily off-palette (26× `#1060FF`, cyan, yellow), carried a fabricated "15,000+ students" claim, and rendered an off-brand blue marketing side-panel (via a CSS `content` pseudo-element) that overlapped the fixed nav.

Decision

Pricing:
- The featured Quran plan (4 days/week) gets a "★ Most Popular" amber badge, a royal-blue ring + subtle tint, so the recommended option is obvious.
- Plan rows brought on-palette (retired `#1a3af5` → `--ea-electric`; `#22c55e` → `--ea-emerald`).

Enrollment:
- Hero rebuilt on-palette (navy hero + amber accent), reusing the global `.form-legacy-hero`; the fabricated "15,000+ students / No credit card" copy is removed and replaced with a truthful process line (free trial, WhatsApp confirmation).
- All off-palette literals converted to palette tokens (`#1060FF`→`var(--ea-electric)`, `rgba(16,96,255,…)`→`rgba(var(--ea-electric-rgb),…)`, `#00B8CC`→`var(--ea-emerald)`, `#FFD100`→`var(--ea-amber)`).
- The decorative 2-column marketing panel (`.enrollment-form-shell > .container-xl::before`, which held the fabricated claim and overlapped the nav) is neutralized; the form now renders as a single clean centered column. `.form-legacy-hero` (globally hidden by app.css because the panel replaced it) is re-shown for the enrollment page only — Contact's trial hero keeps its own panel.

Alternatives Considered

Keeping the marketing side-panel and only recolouring it (rejected — it still overlapped the fixed sticky nav and carried the fabricated metric); a full field-by-field form rebuild (deferred — the field markup works; this pass targets palette, trust, hero, layout, and progress clarity).

Affected Documents

BRAND.md, DESIGN_SYSTEM.md, PAGES.md, QA.md

Affected Components

Components/Pages/Pricing.razor (badge + on-palette plan rows), Components/Pages/Enroll.razor (hero rewrite, palette cleanup, panel removal, co-located styles).

Implementation Notes

Verified via CDP on the live circuit: Pricing featured row shows the "Most Popular" badge; Enroll shows the navy hero with the transparent nav overlay, no "15,000" text anywhere (including pseudo-element content), and a single-column form. Resolves the outstanding items flagged in DD-020. The same marketing-panel/`#1060FF` pattern still exists on the Contact trial form (EPIC 7) — flagged for that sprint.

---

# UX DECISIONS

---

## UX-001

Status

Approved

Title

Contact Strategy

Decision

The Home page contact section replaces the previous free-trial form.

The dedicated Contact page remains available.

---

## UX-002

Status

Approved

Title

Contact Information

Decision

Physical location and embedded maps will not be displayed.

---

## UX-003

Status

Superseded by UX-004

Title

Pricing Toggle

Decision

Pricing is separated into:

Academic

Quran & Islamic

using a toggle while preserving the existing pricing layout.

---

## UX-005

Status

Approved

Title

Courses Uses a 3-Category Switchboard (refines UX-004)

Reason

Owner decision after UX-004. Browsing courses benefits from more granularity than paying does: the Courses switchboard reverts to three categories, while Pricing and Enrollment keep the simpler two-category model.

Decision

- Courses switchboard: **Quran & Arabic**, **Grade 1-8**, **O Level & A Level** (3 categories). Inside the O Level & A Level cards, O-level and A-level pricing are shown as **separate chips** (e.g. "O Level · £12/hr", "A Level · £15/hr").
- Pricing toggle and Enrollment/Contact course-type stay two: **Quran & Arabic** / **Academics** (unchanged from UX-004).

The "Quran & Arabic" label from UX-004 is kept throughout.

Affected Components

Services/StaticCourseData.cs (`CourseCategories` back to 3 keys `Quran`/`OLevel`/`Grade`; `CoursePageCourses` split back with two-segment `|`-delimited O/A prices), Components/Pages/Courses.razor (card redesign + price chips).

Implementation Notes

See DD-024. Enrollment maps both `OLevel` and `Grade` selections to the `Academic` type, so the 2-type enrollment/pricing model is preserved.

---

## UX-004

Status

Approved (Courses portion refined by UX-005)

Title

Two-Category Taxonomy (Quran & Arabic / Academics)

Reason

Owner decision (supersedes UX-003 and overrides the ROADMAP EPIC 6 note that proposed a third "Islamic Studies" category). The site had an inconsistent taxonomy: the Courses switchboard used three categories (Quran & Islamic Studies / O Level·IGCSE·A Level / Grade 1-8), while Pricing, Enrollment, and Trial already used two (Quran / Academic) with mixed labels ("Quran & Islamic" vs "Quran & Arabic").

Decision

The whole site uses exactly two learning categories:

1. Quran & Arabic
2. Academics

Applied consistently across Courses (EPIC 4) and Pricing (EPIC 6), and to the Enrollment / Contact course-type labels for a single site-wide taxonomy. Internal keys stay `Quran` / `Academic`; only display labels and the Courses category set change. The Courses page's former `OLevel` + `Grade` categories are merged into one `Academic` category listing all 11 academic courses.

Affected Documents

PAGES.md, PRODUCT.md

Affected Components

Services/StaticCourseData.cs (`CourseCategories` 3→2; `CoursePageCourses` merges OLevel+Grade→Academic), Components/Pages/Pricing.razor (toggle labels), Components/Pages/Courses.razor (unchanged code — iterates the dict generically), Components/Pages/Enroll.razor + Contact.razor (course-type display labels → "Quran & Arabic").

Implementation Notes

Verified via Chrome DevTools Protocol: Courses shows 2 category cards ("Quran & Arabic", "Academics"); selecting Academics lists all 11 courses; Pricing toggle reads "Quran & Arabic | Academics". Build passes. The enrollment step-2 selector already had exactly two types, so no logic changed there — only the card heading label. Note: the About page's "Quran & Islamic Studies" section heading was intentionally left unchanged (EPIC 7 scope). Islamic Studies remains a course inside the Quran & Arabic track.

---

# ENGINEERING DECISIONS

---

## ED-001

Status

Approved

Title

Minimal Change Policy

Decision

Every implementation must modify the minimum number of files required.

---

## ED-002

Status

Approved

Title

No Unapproved Refactoring

Decision

Working code must not be rewritten without explicit approval.

---

## ED-003

Status

Approved

Title

Component Reuse

Decision

Existing components must always be reused before new components are created.

---

## ED-004

Status

Approved

Title

No Architecture Changes

Decision

Architecture changes require explicit approval.

---

## IMPLEMENTATION DECISIONS

---

## IM-001

Status

Approved

Title

Sprint Isolation

Decision

Every sprint must be independently reviewable and reversible.

---

## IM-002

Status

Approved

Title

Documentation First

Decision

Implementation follows documentation.

Documentation does not follow implementation.

---

## IM-003

Status

Approved

Title

Definition of Done

Decision

A sprint is complete only after:

• Build passes
• QA passes
• Accessibility preserved
• Responsiveness preserved
• Documentation updated

---

# Decision Reference Rules

All future documentation should reference decision IDs where appropriate.

Example:

Decision References

DD-001

ED-002

UX-003

rather than repeating the explanation.

---

# Governance

Existing decisions remain valid until formally superseded.

If a future implementation conflicts with an approved decision, implementation must pause until the decision is revised or a new decision supersedes it.

Historical decisions should never be deleted.

Instead, mark them as:

Deprecated

or

Superseded

to preserve project history.