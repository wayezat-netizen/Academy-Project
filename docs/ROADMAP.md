# ZamZam Academy
# Implementation Roadmap v3

Version: 3.0
Status: Active
Project Phase: Premium Transformation

---

# PURPOSE

This roadmap is the master implementation plan for ZamZam Academy.

Its purpose is NOT simply to complete features.

Its purpose is to transform the website into a premium, modern, trustworthy Quran Academy while preserving the existing architecture, backend, routing, business logic, and maintainability.

Every sprint should produce a noticeable improvement.

If a visitor cannot immediately notice the difference after a sprint, the sprint has failed.

---

# DOCUMENT HIERARCHY

The following documents are the project source of truth.

When documents conflict, higher priority overrides lower priority.

1. CLAUDE.md
2. DECISION_REGISTER.md
3. BRAND.md
4. VISUAL_LANGUAGE.md
5. DESIGN_SYSTEM.md
6. ENGINEERING.md
7. PRODUCT.md
8. PAGES.md
9. QA.md
10. ROADMAP.md

---

# REQUIRED READING

Before every sprint Claude MUST read:

✓ CLAUDE.md

✓ ROADMAP.md

Then ONLY load the required documents.

Example

Home Page Sprint

Read:

BRAND

VISUAL_LANGUAGE

DESIGN_SYSTEM

ENGINEERING

PAGES → Home

QA

Decision Register (if needed)

Do NOT load unrelated documentation.

---

# PRIMARY OBJECTIVE

Transform the website into a premium Quran Academy website.

Allowed

✓ Redesign UI

✓ Improve layouts

✓ Replace sections

✓ Improve cards

✓ Improve typography

✓ Improve spacing

✓ Improve backgrounds

✓ Improve interactions

✓ Improve animations

✓ Improve responsiveness

✓ Improve accessibility

Not Allowed

✗ Rewrite architecture

✗ Replace framework

✗ Replace libraries

✗ Change routing unnecessarily

✗ Break admin panel

✗ Modify backend unless required

---

# GLOBAL IMPLEMENTATION RULES

Every sprint must:

Improve the visual quality.

Improve consistency.

Improve UX.

Improve responsiveness.

Improve maintainability.

Preserve functionality.

Preserve SEO.

Preserve accessibility.

Preserve performance.

---

Never redesign unrelated pages.

Never perform unrelated refactoring.

Never modify files outside the sprint.

Reuse components whenever practical.

---

# REDESIGN POLICY

Unlike previous phases, redesign is ALLOWED.

However:

Redesign only the page or shared components included in the current sprint.

Do not redesign unrelated pages.

Do not introduce inconsistent styles.

Every redesign must follow:

BRAND.md

VISUAL_LANGUAGE.md

DESIGN_SYSTEM.md

---

# SPRINT EXECUTION WORKFLOW

For every sprint:

1. Read required documentation.
2. Understand objective.
3. Audit current implementation.
4. Compare against Brand & Visual Language.
5. Produce the best implementation.
6. Build project.
7. Run QA.
8. Verify responsiveness.
9. Verify accessibility.
10. Mark sprint completed.
11. Wait.

Never begin another sprint automatically.

---

# EPIC 1
GLOBAL BRAND FOUNDATION

Goal

Completely transform the visual identity.

This sprint should make the ENTIRE website feel different.

---

Sprint 1

Scope

Replace the global color system.

Implement Premium Gold branding.

Improve typography scale.

Reduce oversized UI.

Normalize spacing.

Normalize container widths.

Create one premium card system.

Create one premium button system.

Standardize shadows.

Standardize border radius.

Standardize icon sizing.

Replace outdated gradients.

Create premium backgrounds.

Introduce subtle Islamic geometric patterns.

Improve decorative dividers.

Improve section spacing.

Deliverables

Entire site instantly looks more premium.

Files

Global CSS

Design Tokens

Shared Components

Must NOT Modify

Backend

Database

Admin

Business Logic

Acceptance Criteria

✓ Entire website visually improved

✓ Typography consistent

✓ Cards consistent

✓ Buttons consistent

✓ Mobile improved

✓ Build passes

---

# EPIC 2
GLOBAL COMPONENTS

Status: ✅ Complete — accepted as baseline (Navbar transparent-over-hero → glass on scroll + Footer trust bar; see DD-021, DD-022)

Goal

Everything shared across pages feels premium.

---

Sprint 2

Navbar

Redesign completely.

Premium spacing.

Premium hover.

Improved mobile.

Better CTA.

Footer

Redesign completely.

Trust indicators.

Better organization.

Better typography.

Buttons

Create unified system.

Forms

Improve inputs.

Dropdowns.

Validation.

Focus states.

Animations

Improve hover.

Improve transitions.

Acceptance Criteria

Entire website feels cohesive.

---

# EPIC 3
HOME PAGE

Goal

The homepage should become the flagship experience.

Users should immediately trust the academy.

---

Sprint 3

Hero

Redesign completely.

Allowed

Change layout.

Change spacing.

Change typography.

Replace background.

Remove glare.

Reduce dot density.

Replace abstract graphics.

Improve CTA layout.

Improve trust indicators.

Course Section

Replace old list.

Create premium cards.

Better icons.

Better hover.

Why Choose Us

Redesign cards.

Improve hierarchy.

Improve spacing.

Learning Journey

Redesign.

Use timeline/cards.

Teachers Preview

Smaller cards.

Better layout.

Testimonials

Completely redesign.

Parent focused.

Modern cards.

Premium layout.

CTA Banner

Redesign.

Premium conversion section.

Contact Section

Remove location.

Improve form.

Improve layout.

Acceptance Criteria

Homepage feels completely transformed.

Visitor immediately notices improvement.

Build passes.

---

# EPIC 4
COURSES

Status: 🔄 In Review — awaiting approval. 3-category switchboard (Quran & Arabic / Grade 1-8 / O Level & A Level) with redesigned category + course cards and separate O/A price chips. See UX-005, DD-024.

Goal

Make browsing courses enjoyable.

Sprint 4

Redesign course cards.

Reduce size.

Improve spacing.

Better icons.

Improve hierarchy.

Improve hover.

Improve responsiveness.

Improve filtering.

Improve CTA.

Acceptance Criteria

Courses page looks premium.

# EPIC 5
TEACHERS EXPERIENCE

Status: 🔄 In Review — awaiting approval (10-tutor roster + premium on-palette tutor cards; see DD-023)

Goal

Build trust by presenting tutors as highly qualified professionals.

The page should feel premium, credible, and easy to browse.

---

Sprint 5

Scope

Redesign the Teachers page.

Increase tutor count to approximately 10 Quran tutors.

Create smaller premium tutor cards.

Standardize photography presentation.

Improve spacing.

Improve typography.

Display:

• Name
• Specialization
• Qualification
• Experience
• Languages
• Country / Timezone
• Short biography

Improve hover interactions.

Improve responsiveness.

Reuse the global card system.

Must NOT Modify

Authentication

Admin tutor management

Database schema

Acceptance Criteria

✓ Teacher cards consistent

✓ Better information density

✓ Premium appearance

✓ Mobile friendly

✓ Build passes

---

# EPIC 6
PRICING & ENROLLMENT

Goal

Increase clarity and conversions.

Status: 🔄 In Review — awaiting approval. Pricing (recommended-plan highlight + on-palette rows) and Enrollment (on-palette navy hero, removed fabricated claim + off-brand panel, single-column form) redesigned. See DD-025. Categories: 2 (UX-004).

---

Sprint 6

Pricing

Implement category toggle.

Categories (OVERRIDDEN by owner → 2 categories, see UX-004)

• Quran & Arabic
• Academics

Improve pricing hierarchy.

Highlight recommended plans.

Improve comparison.

Enrollment

Redesign enrollment form.

Improve spacing.

Improve validation.

Improve mobile usability.

Improve progress feedback.

Reuse form components.

Acceptance Criteria

✓ Pricing easier to compare

✓ Enrollment simpler

✓ Responsive

✓ Build passes

---

# EPIC 7
ABOUT & CONTACT

Goal

Strengthen credibility and improve storytelling.

---

Sprint 7

About

Unify colors.

Unify spacing.

Improve storytelling.

Improve layouts.

Improve section hierarchy.

Improve imagery.

Contact

Redesign contact page.

Remove location section.

Improve contact form.

Improve CTA.

Maintain accessibility.

Acceptance Criteria

✓ Consistent branding

✓ Better readability

✓ Improved trust

✓ Build passes

---

# EPIC 8
GLOBAL MOTION & MICROINTERACTIONS

Goal

Make the website feel polished.

Animations should support usability, never distract.

---

Sprint 8

Improve:

Hover states

Scroll reveals

Section transitions

Button interactions

Card interactions

Navigation transitions

Form feedback

Loading states

Respect reduced-motion preferences.

Maintain performance.

Acceptance Criteria

✓ Smooth interactions

✓ Consistent animations

✓ No performance degradation

---

# EPIC 9
PERFORMANCE & ACCESSIBILITY

Goal

Production-quality technical polish.

---

Sprint 9

Optimize:

Images

Unused CSS

Unused JavaScript

Layout shifts

Accessibility

Keyboard navigation

ARIA

Color contrast

Focus states

SEO metadata

Acceptance Criteria

✓ Lighthouse improved

✓ WCAG maintained or improved

✓ Responsive

✓ Build passes

---

# EPIC 10
FINAL QA & RELEASE

Goal

Prepare the website for production.

---

Sprint 10

Perform a complete review.

Verify:

Brand consistency

Visual consistency

Typography

Spacing

Cards

Buttons

Forms

Navigation

Footer

Responsive layouts

Accessibility

Performance

Animations

SEO

Cross-browser compatibility

Fix remaining visual inconsistencies.

Do not introduce new features.

Acceptance Criteria

✓ Production ready

✓ No known regressions

✓ QA complete

✓ Build passes

---

# RISK CLASSIFICATION

Low Risk

• Copy changes

• Icons

• Images

• Minor styling

Medium Risk

• Shared components

• Global CSS

• Layout refinements

• Forms

High Risk

• Routing

• Authentication

• Database

• Services

• Architecture

High-risk work must remain isolated to its own sprint.

---

# IMPLEMENTATION RULES

For every sprint:

1. Read the required documentation.

2. Audit the current implementation.

3. Compare against the approved Brand and Visual Language.

4. Reuse existing components whenever practical.

5. Modify the minimum files necessary while achieving the sprint objective.

6. Build the project.

7. Run QA.

8. Verify responsiveness.

9. Verify accessibility.

10. Update ROADMAP.md.

11. Update DECISION_REGISTER.md only if a new approved design or engineering decision was made.

12. Stop and wait for approval.

Never continue to another sprint automatically.

---

# OUTPUT FORMAT

After every sprint report only:

Current Sprint

Files Modified

Summary

Verification

Next Sprint

Keep responses concise.

Do not explain unchanged code.

Do not write unnecessary implementation essays.

---

# DEFINITION OF DONE

A sprint is complete only when:

✓ The sprint objective has been fully achieved.

✓ The visual improvement is immediately noticeable.

✓ The implementation follows:

- CLAUDE.md
- BRAND.md
- VISUAL_LANGUAGE.md
- DESIGN_SYSTEM.md
- ENGINEERING.md
- PAGES.md
- QA.md

✓ Build succeeds.

✓ Existing functionality is preserved.

✓ Accessibility is preserved or improved.

✓ Responsive behavior is preserved or improved.

✓ Animations remain smooth.

✓ No regressions introduced.

✓ No unnecessary files modified.

✓ Code remains production quality.

---

# RESUME WORKFLOW

When a new chat begins:

1. Read ROADMAP.md.

2. Find the first incomplete Epic or Sprint.

3. Read only the documentation required for that sprint.

4. Continue implementation.

Never restart completed work.

Never regenerate documentation.

Never ask which sprint comes next if ROADMAP.md clearly identifies it.

---

# CONTINUE COMMAND

When the user types:

Continue

Claude must:

• Read ROADMAP.md.

• Identify the next incomplete sprint.

• Load only the required documentation.

• Implement only that sprint.

• Build the project.

• Run QA.

• Mark the sprint complete.

• Report the next sprint.

Then stop.

---

# SUCCESS CRITERIA

The project is complete only when:

• The website feels like a premium modern Quran academy.

• Every page follows one cohesive design language.

• Every shared component is consistent.

• Navigation feels polished.

• Animations are refined.

• Forms are intuitive.

• Mobile experience is excellent.

• Accessibility meets modern standards.

• Performance is production-ready.

• The codebase remains clean, maintainable, and aligned with the engineering standards defined in CLAUDE.md.

The objective is not simply to finish tasks.

The objective is to deliver a website that users immediately perceive as trustworthy, premium, modern, and worthy of representing ZamZam Academy.


please analyse this workflow