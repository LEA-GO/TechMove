# Multi-stage build for the TechMove GLMS Web API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TechMove.GLMS.Shared/TechMove.GLMS.Shared.csproj TechMove.GLMS.Shared/
COPY TechMove.GLMS.Api/TechMove.GLMS.Api.csproj TechMove.GLMS.Api/
RUN dotnet restore TechMove.GLMS.Api/TechMove.GLMS.Api.csproj

COPY TechMove.GLMS.Shared/ TechMove.GLMS.Shared/
COPY TechMove.GLMS.Api/ TechMove.GLMS.Api/
RUN dotnet publish TechMove.GLMS.Api/TechMove.GLMS.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN groupadd -r glms && useradd -r -g glms glms \
    && mkdir -p /app/uploads \
    && chown -R glms:glms /app
USER glms

COPY --from=build --chown=glms:glms /app/publish ./

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

ENTRYPOINT ["dotnet", "TechMove.GLMS.Api.dll"]
