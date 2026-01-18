# Technical Notes

This document provides a high-level overview of architectural decisions, performance characteristics, and known constraints of the application.

---

## Architecture Overview

The application is organized into three logical layers:

- **Core**
  - Parsing
  - Domain models
  - Search
- **UI**
  - WinForms presentation
- **Tests**
  - Validation of parsing logic

---

## Parser Design

### Scope
The parser supports a focused subset of the DBC specification relevant to the application:
- Network nodes (`BU_`)
- Messages (`BO_`)
- Signals (`SG_`)
- Signal-level attributes (`BA_ ... SG_`)

Other DBC constructs are intentionally out of scope.

---

### Execution model
Parsing is implemented synchronously. Asynchronous execution is handled at the UI layer where required.

---

### File processing
- Files are read using streaming (`File.ReadLines`)
- Entire files are not loaded into memory at once

---

### Parsing performance
Measured on a local machine:

- ~1200 DBC files
- ~48k messages
- ~365k signals
- ~116k signal attributes

**Parsing time:** ~2.4 seconds  
**Throughput:** ~30,000 files per minute

---

## UI Performance Characteristics

### Observations
Parsing and UI construction were measured independently:

- Parsing completes within a few seconds
- UI tree construction becomes the dominant cost for large datasets

### Explanation
- WinForms `TreeView` is not virtualized
- Each `TreeNode` allocation involves object creation and layout work
- Large node counts significantly increase rendering cost

This behavior is inherent to the control.

---

## Async Strategy

- Asynchronous execution is limited to the UI layer
- Parsing is executed off the UI thread when required
- Core logic remains synchronous and deterministic

---

## Search Design

- Search operates in-memory on parsed documents
- Fully decoupled from UI components
- Supports searching across:
  - files
  - network nodes (BU_)
  - messages
  - signals
  - signal attributes
- Search results contain sufficient metadata for direct navigation

---

## Testing Strategy

- Network node parsing
- Correct handling of identical signal names across messages
- Correct assignment of signal-level attributes
- Support for quoted and multi-token attribute values

---

## Improvements and Scalability

Potential future improvements include:
- Lazy-loading signals on message expansion
- Alternative UI layouts for large datasets
- Progress reporting during long-running loads
- Use of a virtualized control instead of TreeView

---

## Known Limitations
- WinForms TreeView does not scale efficiently for very large node counts
- UI rendering cost dominates once parsing is complete
