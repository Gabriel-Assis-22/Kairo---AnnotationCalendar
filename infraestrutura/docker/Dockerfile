FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY aplicacoes/backend/Kairo.sln aplicacoes/backend/
COPY aplicacoes/backend/Kairo.Api/Kairo.Api.csproj aplicacoes/backend/Kairo.Api/
COPY aplicacoes/backend/Kairo.Core/Kairo.Core.csproj aplicacoes/backend/Kairo.Core/

RUN dotnet restore aplicacoes/backend/Kairo.Api/Kairo.Api.csproj

COPY aplicacoes/backend/ aplicacoes/backend/

RUN dotnet publish aplicacoes/backend/Kairo.Api/Kairo.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/armazenamento/anexos && chown -R app:app /app
USER app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build --chown=app:app /app/publish .

ENTRYPOINT ["dotnet", "Kairo.Api.dll"]
