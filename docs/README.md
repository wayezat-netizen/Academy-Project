# ZamZam Academy
# Documentation Guide

Version: 2.0

---

# Purpose

This directory contains the official documentation governing the design, engineering, implementation, quality assurance, and maintenance of the ZamZam Academy website.

These documents serve as the single source of truth for both human developers and AI assistants (Claude, ChatGPT, etc.).

All implementation work must follow this documentation.

---

# Documentation Structure

## 01-PRODUCT.md

Defines the product vision.

Contains:

- Mission
- Goals
- Target audience
- User journeys
- Business objectives
- Success metrics

---

## 02-BRAND.md

Defines the brand identity.

Contains:

- Brand values
- Tone of voice
- Colour palette
- Typography
- Imagery
- Iconography
- Logo usage

---

## 03-VISUAL_LANGUAGE.md

Defines the visual direction.

Contains:

- Visual philosophy
- Premium aesthetic
- Layout rhythm
- Background treatments
- Motion philosophy
- Card appearance
- Overall design language

---

## 04-DESIGN_SYSTEM.md

Defines reusable UI standards.

Contains:

- Components
- Design tokens
- Typography
- Spacing
- Colours
- Layout
- Navigation
- Hero system
- Cards
- Forms
- Accessibility

---

## 05-ENGINEERING.md

Defines implementation standards.

Contains:

- Engineering philosophy
- Scope control
- Refactoring rules
- Code quality
- Performance
- CSS rules
- Component reuse
- Token efficiency
- Output expectations

---

## 06-ROADMAP.md

Defines project execution.

Contains:

- Phases
- Epics
- Sprint workflow
- Dependencies
- Risks
- Technical debt
- Definition of Ready
- Definition of Done

---

## 07-PAGES.md

Defines every page and section.

Contains:

- Business goals
- User goals
- Section order
- Component expectations
- CTA strategy
- Accessibility
- SEO
- Performance
- Behaviour

---

## 08-QA.md

Defines quality requirements.

Contains:

- QA process
- Acceptance criteria
- Regression testing
- Accessibility validation
- Responsive validation
- Release readiness

---

## 09-DECISION_REGISTER.md

Maintains project history.

Contains:

- Product decisions
- Design decisions
- UX decisions
- Engineering decisions
- Implementation decisions

Every significant decision receives a unique ID.

---

## CLAUDE.md

Defines how Claude should operate.

Contains:

- Context loading
- Scope control
- Workflow
- Output format
- Engineering behaviour
- Design preservation
- Self-validation
- Forbidden actions

This document governs all AI-assisted implementation.

---

# Reading Order

Before beginning implementation, read the documentation in the following order:

1. PRODUCT.md
2. BRAND.md
3. VISUAL_LANGUAGE.md
4. DESIGN_SYSTEM.md
5. ENGINEERING.md
6. ROADMAP.md
7. PAGES.md
8. QA.md
9. DECISION_REGISTER.md
10. CLAUDE.md

This order ensures the project is understood from strategy through execution.

---

# Source of Truth

Each document owns a specific domain.

| Topic | Source of Truth |
|--------|-----------------|
| Product Strategy | PRODUCT.md |
| Brand Identity | BRAND.md |
| Visual Direction | VISUAL_LANGUAGE.md |
| UI Standards | DESIGN_SYSTEM.md |
| Engineering Standards | ENGINEERING.md |
| Project Execution | ROADMAP.md |
| Page Behaviour | PAGES.md |
| Quality Assurance | QA.md |
| Historical Decisions | DECISION_REGISTER.md |
| AI Workflow | CLAUDE.md |

Avoid duplicating information across documents.

Update the appropriate source document instead.

---

# Document Precedence

If guidance conflicts, resolve it in the following order:

1. DECISION_REGISTER.md
2. CLAUDE.md
3. ENGINEERING.md
4. DESIGN_SYSTEM.md
5. PAGES.md
6. VISUAL_LANGUAGE.md
7. BRAND.md
8. PRODUCT.md
9. ROADMAP.md
10. QA.md

When a conflict is identified, update the documentation rather than making assumptions.

---

# Updating Documentation

Documentation is a living system.

Whenever a significant decision is approved:

1. Update the relevant document.
2. Add an entry to DECISION_REGISTER.md.
3. Update ROADMAP.md if implementation sequencing changes.
4. Update PAGES.md if page behaviour changes.
5. Update QA.md if verification requirements change.

Documentation should always remain synchronized with implementation.

---

# Working Principles

All implementation should follow these principles:

- Preserve existing architecture.
- Reuse before creating.
- Prefer minimal changes.
- Respect approved design decisions.
- Avoid unnecessary refactoring.
- Maintain accessibility.
- Preserve responsiveness.
- Keep code production-ready.
- Keep implementation reviewable.
- Optimize for maintainability rather than novelty.

---

# Definition of Success

The project is considered successful when:

- The implementation matches the documented product vision.
- The user experience is consistent across all pages.
- The codebase remains clean and maintainable.
- Every sprint is independently reviewable.
- The website is responsive, accessible, and performant.
- AI-assisted implementation remains predictable and repeatable.

---

# Final Principle

When uncertain:

Do not assume.

Consult the documentation.

If the documentation is unclear, seek clarification before implementation.

Documentation always guides implementation—not the other way around.