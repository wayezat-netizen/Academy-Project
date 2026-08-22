# ZamZam Academy
# Design System
Version: 2.0
Status: Approved

---

# 1. Purpose

This document defines every reusable design decision used throughout the ZamZam Academy website.

It is the implementation source of truth for all UI work.

All new pages, components, layouts, and interactions must conform to this specification.

If a component or style is not defined here, it must not be introduced without updating this document.

---

# 2. Design Principles

Every interface decision must satisfy the following principles.

• Consistency over creativity.
• Simplicity over complexity.
• Readability over decoration.
• Trust over marketing.
• Refinement over visual effects.
• Reuse over duplication.
• Accessibility over aesthetics.
• Performance over unnecessary animation.

---

# 3. Design Tokens

All reusable values should be treated as design tokens.

Never hardcode values that already exist.

Whenever possible, reference existing variables or create reusable tokens instead of introducing one-off values.

Token categories include:

• Colors
• Typography
• Spacing
• Radius
• Borders
• Shadows
• Motion
• Breakpoints
• Container widths
• Z-index
• Opacity

---

# 4. Color System

The exact color palette is defined in BRAND.md.

Implementation rules:

Primary
- Deep Navy

Accent
- Brand Amber

Secondary
- Royal Blue

Success
- Emerald Green

Surface
- Warm Ivory

Neutral
- White

Text
- Charcoal

Rules:

• Never introduce additional brand colors.
• Never create page-specific color palettes.
• Never use gradients unless explicitly defined.
• Accent color must remain visually restrained.

---

# 5. Typography

Typography hierarchy is fixed.

Levels:

Display

H1

H2

H3

H4

Body Large

Body

Body Small

Caption

Rules:

• Maintain a clear hierarchy.
• Do not invent intermediate sizes.
• Keep font family consistent.
• Reduce overall scale by approximately 10–15% from the current implementation.
• Preserve readability on all breakpoints.

---

# 6. Spacing System

Use a single spacing scale.

Approved spacing values:

4
8
12
16
24
32
48
64
96
128

Rules:

• No arbitrary spacing values.
• Prefer multiples from the approved scale.
• Preserve consistent vertical rhythm.

---

# 7. Layout System

One layout system across the website.

Rules:

• Consistent container widths.
• Consistent section spacing.
• Consistent grid alignment.
• Predictable margins.
• Responsive by default.

Never create page-specific layout systems.

---

# 8. Navigation

There is one global navigation component.

Requirements:

• Shared across all pages.
• Identical height.
• Identical spacing.
• Identical behavior.
• Shared CTA placement.
• Shared mobile implementation.

Do not create variations.

---

# 9. Hero System

All page heroes inherit from one master design.

Shared:

• Height
• Layout
• Typography
• Background treatment
• CTA alignment
• Responsive behaviour

Only content changes.

---

# 10. Button System

Approved variants:

Primary

Secondary

Outline

Text

Rules:

• Consistent heights.
• Consistent radius.
• Consistent padding.
• Shared hover states.
• Shared focus states.
• Shared disabled states.

Do not introduce page-specific buttons.

---

# 11. Card System

All cards belong to one family.

Variants:

Course

Teacher

Pricing

Testimonial

Statistic

Feature

Every variant inherits:

• Radius
• Shadow
• Border
• Padding
• Hover behaviour
• Typography hierarchy

Rules:

• Cards should feel compact.
• Cards should not dominate the layout.
• Cards should prioritise readability.

---

# 12. Form System

All forms use the same visual language.

Includes:

• Inputs
• Textareas
• Dropdowns
• Checkboxes
• Radio buttons
• Validation
• Errors
• Success states

Requirements:

• Accessible labels.
• Consistent spacing.
• Predictable validation.
• Mobile friendly.

---

# 13. Icons

One icon family.

Consistent:

• Size
• Stroke
• Alignment
• Spacing

Avoid decorative icons.

---

# 14. Images

Photography should appear:

• Professional
• Authentic
• High resolution
• Consistent aspect ratios

Avoid:

• Low-quality images
• Mixed image styles
• Distracting backgrounds

---

# 15. Backgrounds

Approved backgrounds:

Warm Ivory

Soft White

Deep Navy

Subtle Pattern

Soft Radial Lighting

Rules:

• Never combine multiple decorative treatments in one section.
• Patterns must remain low opacity.
• Decorative backgrounds must never reduce readability.

---

# 16. Shadows & Elevation

One elevation system.

Light

Medium

High

Rules:

• Use subtle shadows.
• Avoid heavy floating effects.
• Maintain consistency.

---

# 17. Borders & Radius

Approved radius values only.

Approved border styles only.

No component should introduce custom border treatments.

---

# 18. Motion System

Approved animations:

Fade

Fade Up

Scale

Slide

Stagger

Rules:

• Duration should remain consistent.
• Motion should communicate hierarchy.
• Motion should never distract.
• Respect reduced motion preferences.

---

# 19. Responsive Behaviour

The website is mobile-first.

Requirements:

Desktop

Laptop

Tablet

Mobile

Rules:

• Maintain hierarchy.
• Preserve usability.
• Avoid oversized spacing.
• Avoid oversized typography.
• Optimise information density without sacrificing accessibility.

---

# 20. Accessibility

Requirements:

• WCAG 2.2 AA
• Keyboard support
• Focus indicators
• Semantic HTML
• Screen reader compatibility
• Reduced motion
• Contrast compliance

Accessibility is mandatory.

---

# 21. Reuse Policy

Before creating any component:

1. Search for an existing implementation.
2. Reuse it.
3. Extend it if necessary.
4. Only create a new component if no suitable option exists.

Duplicate components are not permitted.

---

# 22. Consistency Rules

Every page must appear to have been designed and implemented as part of the same product.

Never introduce:

• New shadows
• New spacing systems
• New typography
• New card styles
• New layouts
• New animations
• New navigation styles

Consistency takes priority over novelty.

---

# 23. Definition of Done

A UI task is complete only if:

✓ Design System is followed.
✓ Accessibility is preserved.
✓ Responsiveness is preserved.
✓ Existing functionality remains intact.
✓ No unrelated UI changed.
✓ No duplicate components introduced.
✓ No arbitrary values introduced.
✓ Build succeeds.
✓ QA passes.

---

# 24. Governance

This document governs all UI implementation.

If a requested change conflicts with this Design System, implementation must pause until the specification is updated or an explicit exception is approved.