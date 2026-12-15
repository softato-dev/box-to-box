FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app

# Copy project files
COPY src/MailMigrator.Core/ ./src/MailMigrator.Core/
COPY src/MailMigrator.Desktop/ ./src/MailMigrator.Desktop/
COPY src/MailMigrator.Tests/ ./src/MailMigrator.Tests/
COPY MailMigrator.slnx ./

# Restore and build
RUN dotnet restore MailMigrator.slnx
RUN dotnet publish src/MailMigrator.Desktop/MailMigrator.Desktop.csproj -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/runtime:11.0
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MailMigrator.Desktop.dll"]
