# Blazor Azure PHP Migration Framework

This project demonstrates how an existing PHP application can be hosted, modernized, and progressively migrated using Microsoft technologies without requiring a full rewrite.

The solution allows organizations to continue running their PHP application while adopting .NET, Blazor, Microsoft Entra ID, Azure App Service, and modern DevOps practices.

---

## Architecture Overview

```text
+------------------------------------+
|           Microsoft Entra ID       |
+----------------+-------------------+
                 |
                 v
+------------------------------------+
|         ASP.NET Core / Blazor      |
|                                    |
|  - Authentication                  |
|  - Navigation                      |
|  - Shared Layout                   |
|  - New Features                    |
+----------------+-------------------+
                 |
                 v
+------------------------------------+
|            Existing PHP Pages      |
|                                    |
|  - Legacy Business Logic           |
|  - Existing Workflows              |
|  - Gradual Migration Candidate     |
+----------------+-------------------+
                 |
                 v
+------------------------------------+
|          Azure App Service         |
+------------------------------------+
```

---

## Migration Strategy

Rather than performing a costly "big bang" rewrite, existing PHP functionality can be wrapped and hosted within a modern .NET environment.

The application can be migrated incrementally, reducing project risk and allowing business functionality to remain operational throughout the migration.

### Phase 1 - Host Existing PHP Application

- Deploy the existing PHP application to Azure App Service.
- Configure Microsoft Entra ID authentication.
- Establish a unified user experience.
- Continue operating existing PHP functionality with minimal code changes.

### Phase 2 - Introduce Blazor

- Create a Blazor front-end.
- Implement shared navigation and layout.
- Integrate Microsoft Entra authentication.
- Route users between Blazor pages and legacy PHP pages.

### Phase 3 - Page-by-Page Conversion

Convert functionality gradually:

| Legacy PHP | New Blazor |
|------------|-----------|
| Login | Entra Authentication |
| Dashboard | Blazor Dashboard |
| Reports | Blazor Reports |
| Administration | Blazor Administration |

Benefits:

- No full rewrite required.
- Reduced migration risk.
- Business continuity maintained.
- Easier testing and validation.

### Phase 4 - Retire Legacy PHP

As each feature is migrated:

- Remove corresponding PHP pages.
- Consolidate business logic into .NET services.
- Modernize APIs and data access.
- Reduce maintenance overhead.

Eventually the application becomes a fully native ASP.NET Core and Blazor solution.

---

## Microsoft Entra ID Integration

The solution uses Microsoft Entra ID for centralized authentication and authorization.

Features:

- Single Sign-On (SSO)
- Multi-Factor Authentication (MFA)
- Conditional Access Policies
- Centralized User 
