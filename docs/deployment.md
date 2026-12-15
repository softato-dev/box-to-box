# Deployment

## Local Development

```bash
# Clone the repository
git clone https://github.com/robots4u/mailmigrator.git
cd mailmigrator

# Build
dotnet build src/MailMigrator.slnx

# Run
dotnet run --project src/MailMigrator.Desktop
```

## Docker Deployment

```bash
# Build image
docker build -t mailmigrator:latest .

# Run container
docker run -it --rm mailmigrator:latest
```

## Docker Compose

```yaml
version: '3.8'
services:
  mailmigrator:
    build: .
    environment:
      - DISPLAY=${DISPLAY}
    volumes:
      - /tmp/.X11-unix:/tmp/.X11-unix
    network_mode: host
```

## Production Considerations

- Code signing for Windows/macOS distribution
- Auto-updater integration
- Telemetry (opt-in)
- Multi-language support
