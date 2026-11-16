# Policy Core Domain (Implemented Model)

## Core Principle

GIMS is a **Policy-first insurance system**.

Policy represents the **contract identity**.

All changes are introduced through **Endorsements**, and the **effective system truth is represented by PolicyVersions**.

---

## Model Overview

Customer → PolicyHolder → Policy  
                    ↓  
              PolicyEndorsements (change events)  
                    ↓  
              PolicyVersions (effective truth)  
                    ↓  
              PolicyVersionRisks (exposure)  

---

## Concept Definitions

### Policy
- Represents the **contract anchor**
- Stable identity (does not change frequently)
- Owns:
  - Endorsements
  - PolicyVersions

---

### PolicyEndorsement

Represents a **requested and approved business change**.

#### Responsibilities:
- Captures intent (New Business, Renewal, MTA, Cancellation, etc.)
- Carries:
  - Effective date
  - Category
  - Reason
  - Approval state

#### States:
- Draft
- Approved
- Effective

#### Important Rule:
- Only one Draft or Approved endorsement may exist at a time

---

### PolicyVersion

Represents the **effective state of the policy at a point in time**.

#### Created by:
- Applying an **Approved Endorsement**

#### Contains:
- Effective period (From / To)
- Snapshot of:
  - Risks
  - Allocation
  - Financial state

#### Important Rule:
- PolicyVersions are **time-bound**
- Previous versions may be truncated when new endorsements apply

---

### PolicyVersionRisks

Represents **risk exposure at a given policy version**.

#### Characteristics:
- Belongs to a PolicyVersion
- Defines:
  - Exposure
  - Coverage scope

---

## Endorsement Application Flow

1. Create Endorsement (Draft)
2. Approve Endorsement
3. Apply Endorsement
4. Create PolicyVersion
5. Adjust previous versions if required

---

## Time Model (CRITICAL)

PolicyVersions define coverage periods:

- Each version has:
  - EffectiveFrom
  - EffectiveTo

### Rules:

- Versions must NOT overlap
- Mid-term endorsements:
  - Shorten previous version
- Renewal:
  - Creates new period
- Cancellation:
  - Ends coverage early

---

## Version Resolution

System resolves policy state using:

```csharp
GetVersionAt(date)

Rule:

Always resolve effective version by date
If no version exists → error