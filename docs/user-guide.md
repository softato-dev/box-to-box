# User Guide

## Getting Started

1. Launch BoxToBox
2. Click "New Migration Job"
3. Enter source server details (IMAP server, credentials)
4. Enter destination server details
5. Select data types to migrate (emails, calendars, contacts)
6. Click "Start Migration"
7. Monitor progress in the dashboard

## Supported Protocols

| Protocol            | Description               | Default Port |
| ------------------- | ------------------------- | ------------ |
| IMAP                | Email retrieval           | 993 (SSL)    |
| CalDAV              | Calendar synchronization  | 443 (SSL)    |
| CardDAV             | Contact synchronization   | 443 (SSL)    |
| Microsoft Graph API | Microsoft 365 integration | 443 (SSL)    |

## Encryption

All data is encrypted locally using AES-256 before transmission. Encryption keys are stored locally and never transmitted.

## Troubleshooting

- **Connection failed**: Verify server address, port, and credentials
- **Authentication failed**: Check username and password
- **Slow migration**: Reduce concurrent connections in settings
