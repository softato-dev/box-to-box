FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app

# Copy project files
COPY src/BoxToBox.Core/ ./src/BoxToBox.Core/
COPY src/BoxToBox.Desktop/ ./src/BoxToBox.Desktop/
COPY src/BoxToBox.Tests/ ./src/BoxToBox.Tests/
COPY BoxToBox.slnx ./

# Restore and build
RUN dotnet restore BoxToBox.slnx
RUN dotnet publish src/BoxToBox.Desktop/BoxToBox.Desktop.csproj -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/runtime:11.0
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BoxToBox.Desktop.dll"]
