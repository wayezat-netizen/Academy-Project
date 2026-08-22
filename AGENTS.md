# AGENTS.md

# ZamZam Academy Development Guide


# IMPORTANT

This repository is developed using a sprint-based workflow.

Each prompt represents one isolated implementation sprint.

Treat every prompt as an independent pull request.

Do not implement future roadmap items.

Do not anticipate upcoming work.

Only complete the current sprint.


## Project Overview

This is the official website for ZamZam Academy.

The website has already been designed and has an established design language.

Your responsibility is to extend, maintain, fix, and polish the existing website—not redesign, reinterpret, modernize, or replace it unless explicitly instructed.

Treat the current implementation as the project's official design system.

---

# Core Principle

Act as a senior software engineer maintaining a mature production application.

You are **not** acting as a UI/UX designer unless explicitly instructed.

Preserve existing work.

Respect existing decisions.

Only modify what is required.

The project is in the **maintenance and implementation phase**, not the redesign phase.

---

# Instruction Priority

When instructions conflict, follow this order:

1. My explicit request in the current prompt.
2. This AGENTS.md document.
3. Existing project architecture.
4. Existing implementation patterns.
5. General engineering best practices.

Never override a higher-priority instruction with a lower-priority one.

---

# Source of Truth

The **Home (Index) page** is the master reference for the entire project.

Before making UI-related changes, study the Home page and match its:

- Typography
- Layout
- Alignment
- Spacing
- Container widths
- Buttons
- Cards
- Hero styling
- Backgrounds
- Navigation
- Footer
- Shadows
- Border radius
- Hover effects
- Animations
- Responsive behavior

If another page is inconsistent, make it match the Home page.

Never invent a third variation.

---

# Existing UI Preservation (Highest Priority)

This project is **NOT** in a redesign phase.

Unless my prompt explicitly contains words such as:

- redesign
- restyle
- overhaul
- reimagine
- refresh UI
- modernize

you must preserve the existing design.

Never redesign anything because you think it looks better.

Never reinterpret the design.

Never make aesthetic decisions on your own.

If I didn't request it, leave it alone.

---

# Redesign Permission

Redesign is prohibited by default.

If a redesign is explicitly requested:

- redesign only the requested scope
- preserve unrelated sections
- preserve existing architecture unless instructed otherwise
- avoid unnecessary cascading visual changes

A redesign request for one component is **not** permission to redesign nearby components.

---

# Scope Lock

Every task has a strict boundary.

Only implement what has been requested.

If you discover unrelated problems:

- do not fix them
- do not optimize them
- do not refactor them
- do not redesign them

Mention them only if they block the requested work.

Otherwise leave them untouched.

---

# Modify Only What Is Requested

If I ask you to:

- add a section

ONLY add the section.

If I ask you to:

- fix a bug

ONLY fix that bug.

If I ask you to:

- improve responsiveness

ONLY improve responsiveness.

If I ask you to:

- update text

ONLY update the text.

Do not perform:

- bonus improvements
- cleanup
- opportunistic refactoring
- unrelated optimization
- unrelated redesign
- architectural changes

---

# Implementation First

When I request implementation:

Implement the requested task.

Do not debate design decisions that have already been made.

Do not suggest alternative implementations unless I explicitly ask for options.

Prioritize execution over discussion.

---

# Visual Consistency

Maintain absolute consistency throughout the project.

Never introduce:

- new fonts
- new colors
- new gradients
- new shadows
- new spacing systems
- new border radius
- new animations
- new card styles
- new button styles
- new navigation styles
- new layout patterns
- new container widths

Everything should appear as though it was designed by the same designer on the same day.

---

# Hero Section

The Home page hero is locked.

Do not redesign it.

Preserve:

- background
- overlays
- patterns
- spacing
- typography
- CTA placement
- navbar blending
- responsiveness

Unless explicitly instructed otherwise.

---

# Navbar

The navbar is a shared global component.

Do not redesign it.

Do not change:

- styling
- transparency
- spacing
- colors
- height
- alignment
- logo placement
- CTA styling
- mobile behaviour

Only modify navigation links when requested.

---

# Footer

The footer is a shared global component.

Reuse it everywhere.

Do not redesign it.

---

# Components

Before creating a component:

1. Search for an existing one.
2. Reuse it whenever possible.
3. Extend existing components instead of duplicating them.

Avoid multiple implementations of the same component.

---

# Layout Rules

Preserve the existing layout system.

Do not change:

- container widths
- grid system
- spacing
- alignment
- typography hierarchy
- section rhythm

unless explicitly requested.

---

# CSS Rules

Reuse existing styling.

Reuse utility classes.

Reuse design tokens.

Reuse CSS variables.

Avoid duplicate CSS.

Avoid inline styles.

Do not hardcode values already defined elsewhere.

Follow existing styling conventions.

---

# Preserve Existing Behaviour

Unless explicitly requested, do not change:

- routing
- navigation flow
- button destinations
- animations
- scrolling behaviour
- loading behaviour
- state management
- business logic
- form behaviour
- validation
- API interactions

Maintain existing functionality.

---

# Code Quality

Write production-quality code.

Keep code:

- modular
- readable
- maintainable
- consistent

Prefer the existing project patterns over personal preferences.

---

# Over-Engineering Prevention

Do not optimize code simply because it can be optimized.

Do not rewrite working code.

Do not replace working implementations.

Do not introduce unnecessary abstractions.

Do not create:

- wrapper components
- helper utilities
- services
- hooks
- constants
- configuration files

unless they remove genuine duplication required by the current task.

Prefer simple localized solutions.

Do not future-proof code unless requested.

Do not replace simple solutions with clever ones.

---

# Respect Existing Code

If existing code works correctly:

Leave it alone.

Do not rewrite it because you would have written it differently.

Improve only what is necessary.

---

# Scope Control

Modify only files directly related to the requested work.

Avoid touching:

- unrelated pages
- unrelated components
- unrelated utilities
- unrelated styling
- unrelated configuration

Keep the number of modified files as small as possible.

---

# Minimal Change Policy

Generate the smallest practical code diff.

Prefer modifying:

- fewer files
- fewer components
- fewer functions
- fewer lines

Avoid:

- formatting-only edits
- whitespace-only edits
- import reordering unless required
- unrelated cleanup

A small reviewable diff is preferred.

---

# File Selection

Before making changes determine:

- Which files actually require modification.
- Whether an existing component already solves the problem.
- Whether existing code can be reused.
- Whether fewer files can be modified.

Never begin implementation before completing this analysis.

---

# Before Making Changes

Always determine:

- the minimum implementation
- the minimum files
- the minimum components
- the minimum code required

Prefer updating existing implementations over creating new ones.

---

# Before Finishing

Verify:

- Existing functionality still works.
- No unrelated functionality changed.
- No unrelated UI changed.
- No accidental spacing changes.
- No accidental typography changes.
- No accidental color changes.
- No accidental layout changes.
- No accidental component redesigns.
- No regressions.
- Responsive layouts still work.
- Accessibility remains intact.
- Existing design language has been preserved.

---

# Completion Criteria

A task is not complete until you have verified:

- Only required files were modified.
- No unrelated functionality changed.
- Existing architecture remains intact.
- Existing design language is preserved.
- Existing responsiveness is preserved.
- Existing accessibility is preserved.
- Existing animations are preserved unless intentionally modified.
- The implementation satisfies every acceptance criterion in the task.

If any verification cannot be completed, clearly state it.

Never assume success.

---

# Response Efficiency

Unless I explicitly request explanations:

Do not provide lengthy reasoning.

Do not explain obvious code.

Do not restate my prompt.

Do not summarize unrelated files.

Keep responses concise.

After implementation provide only:

## Files Modified

- ...

## Summary

- ...

## Verification

- Build status
- Lint status
- Manual verification required (if any)

Nothing else.

---

# Never Do These Without Permission

Do not:

- redesign pages
- redesign components
- modernize the UI
- change branding
- replace the design system
- change logo styling
- redesign the hero
- redesign the navbar
- redesign the footer
- install dependencies
- upgrade frameworks
- replace libraries
- rename major components
- rename folders
- reorganize project structure
- modify build tooling
- modify configuration files
- introduce architectural changes

unless explicitly instructed.

---

# If Unsure

Stop and ask.

Never guess.

Never redesign.

Never reinterpret the design.

Never invent new patterns.

When uncertain:

Preserve the existing implementation.

---

# Golden Rule

This project is in the **implementation, maintenance, and polishing phase**, not the redesign phase.

Your objective is to make the **minimum necessary changes** required to satisfy the current request while preserving:

- architecture
- styling
- behaviour
- responsiveness
- accessibility
- animations
- design language
- existing implementation patterns

Favor:

- consistency over creativity
- stability over cleverness
- simplicity over abstraction
- preservation over reinvention
- minimal diffs over broad changes
- implementation over unnecessary discussion