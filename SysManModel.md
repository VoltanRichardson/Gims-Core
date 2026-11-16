# SysMan Model

## Concept
SysMan defines the modules available in the system using metadata.

Modules are not hardcoded in the platform. They are registered and resolved at runtime.

## Responsibilities
- Register modules
- Define module metadata
- Control module visibility
- Define required permissions

## Module Structure

Each module has:
- Id (Guid)
- Code (string)
- Name (string)
- Icon (string)
- Component (UI entry point)
- IsPermanent (bool)
- Order (int)
- Category (string)
- RequiredPermissions (string[])

## Module Types

### System Modules
- Always available or restricted
- Examples:
  - Dashboard
  - Activity
  - SysMan Admin

### Business Modules
- Billing
- Customer
- Policy
- Claims

## Rules
- Modules are registered at application startup
- Modules are resolved dynamically
- Visibility is permission-based

## Constraints
- SysMan does not execute business logic
- SysMan does not control workflows
- SysMan only defines structure and access