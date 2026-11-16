# Policy Workflow (Implemented Model)

## Concept

Policy workflow defines how a Policy evolves over time through:

- Endorsements (business changes)
- PolicyVersions (effective state)
- Controlled transitions

Workflow behavior is driven by **commands**, not UI actions.

---

## Core Flow

The Policy workflow follows this sequence:

1. Create Policy
2. Create Endorsement (Draft)
3. Approve Endorsement
4. Apply Endorsement
5. Generate PolicyVersion
6. Use Version for downstream processes

---

## Key Principle

- Policy = identity
- Endorsement = change request / intent
- PolicyVersion = system truth

---

## Workflow States

### PolicyEndorsement State

- Draft
- Approved
- Effective

### Financial State (within Version snapshot)

- Draft
- Calculated
- Reported
- Posted
- Locked

---

## Commands

Workflows are triggered ONLY through commands.

---

### 1. CreatePolicy

```text
Command: CreatePolicy