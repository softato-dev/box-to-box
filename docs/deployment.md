# Deployment

## Local Development

```bash
# Clone the repository
git clone https://github.com/robots4u/boxtobox.git
cd boxtobox

# Build
dotnet build src/BoxToBox.slnx

# Run
dotnet run --project src/BoxToBox.Desktop
```

## Docker Deployment

```bash
# Build image
docker build -t boxtobox:latest .

# Run container
docker run -it --rm boxtobox:latest
```

## Docker Compose

```yaml
version: "3.8"
services:
  boxtobox:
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
