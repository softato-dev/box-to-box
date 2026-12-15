# MailMigrator - Email & Calendar Migration Tool

## Overview

MailMigrator is an open-source desktop application for migrating email, calendar, and contact data between different providers. It supports IMAP, CalDAV, CardDAV, and Microsoft Graph API protocols, with local encryption for data privacy.

## Features

- **Multi-protocol support**: IMAP, CalDAV, CardDAV, Microsoft Graph API
- **Local encryption**: AES-256 encryption for all migrated data at rest
- **Cross-platform**: Windows, Linux, macOS (Avalonia UI)
- **One-click migration**: Simple wizard-based interface
- **Data portability**: Move data between any supported providers
- **Open source**: MIT licensed

## Architecture

```
MailMigrator/
├── MailMigrator.Core/     # Core library (models, services, interfaces)
├── MailMigrator.Desktop/  # Avalonia UI desktop application
└── MailMigrator.Tests/    # Unit and integration tests
```

## Prerequisites

- .NET 11 SDK or later
- Avalonia UI templates (`dotnet new install Avalonia.Templates`)

## Building

```bash
cd src
dotnet build MailMigrator.slnx
```

## Running

```bash
cd src/MailMigrator.Desktop
dotnet run
```

## Docker

```bash
docker build -t mailmigrator .
docker run -it mailmigrator
```

## Configuration

Edit `appsettings.json` to configure default server settings, encryption keys, and migration options.

## Testing

```bash
dotnet test
```

## License

MIT License - see LICENSE file for details.

## Contributing

Contributions are welcome! Please read the contributing guidelines first.

## Support

For issues and feature requests, please use the GitHub issue tracker.
