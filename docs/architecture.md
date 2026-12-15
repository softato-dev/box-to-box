# Architecture

## Overview

MailMigrator follows a layered architecture with clear separation of concerns:

```
┌─────────────────────────────────────────┐
│     MailMigrator.Desktop (Avalonia UI)   │
├─────────────────────────────────────────┤
│     MailMigrator.Core (Business Logic)   │
├─────────────────────────────────────────┤
│     External Protocols (IMAP, CalDAV)    │
└─────────────────────────────────────────┘
```

## Layers

### 1. Presentation Layer (MailMigrator.Desktop)
- Avalonia UI for cross-platform desktop
- ViewModels for data binding
- Views for user interaction

### 2. Business Logic Layer (MailMigrator.Core)
- Migration orchestration
- Protocol clients (IMAP, CalDAV, CardDAV)
- Encryption services
- Data models

### 3. Data Access Layer
- Protocol-specific implementations
- Local storage for encryption keys
- Migration job persistence

## Design Patterns

- **Dependency Injection**: All services registered via Microsoft.Extensions.DependencyInjection
- **Repository Pattern**: Abstract data access through interfaces
- **MVVM**: Model-View-ViewModel for UI separation
- **Result Pattern**: Consistent error handling with Result<T>

## Security

- AES-256 encryption for all data at rest
- Secure credential storage
- No data sent to third-party servers
