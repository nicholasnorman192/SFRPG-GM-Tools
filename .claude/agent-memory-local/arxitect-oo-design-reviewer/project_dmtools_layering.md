---
name: dmtools-layering-state
description: DmTools .NET solution layering and recurring OO issues seen in the Dec 2026 review; use to check whether they were fixed
metadata:
  type: project
---

Solution is mid-refactor to clean architecture. Project refs (as of 2026-12-07): Api -> Application, Core, DbInfrastructure; Core -> Repository; Repository -> Data, DbInfrastructure, Shared; DbInfrastructure -> Application, Data, Shared; Application -> Data.

Recurring issues found: Core/Repository depend inward-wrong (Core refs Repository, Repository refs concrete DbInfrastructure); IQueryable leaks from Repository into Core service; AutoMapper scans only the Application assembly so Core profiles are missed; Program.cs never calls AddCoreServices; reflective "I{Name}" DI convention in DmTools.Shared; static-abstract ISeeder invoked via reflection.

**Why:** reviewer-memory-guide.md did not exist at agents/ path, so this note is the only memory.
**How to apply:** on re-review, grep these first to see if they were fixed (verify before asserting).
