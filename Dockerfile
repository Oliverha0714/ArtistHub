# Stufe 1: bauen (grosses SDK-Image)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/ArtistHub.Web/ src/ArtistHub.Web/
RUN dotnet publish src/ArtistHub.Web/ArtistHub.Web.csproj -c Release -o /app

# Stufe 2: ausfuehren (kleines Runtime-Image)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /data /home/app/.aspnet/DataProtection-Keys \
    && chown -R $APP_UID /data /home/app/.aspnet
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ArtistHub.Web.dll"]
