FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy entire repo (because compose context is root)
COPY YoutubeTracker.ChannelService/ YoutubeTracker.ChannelService/

# Move into the service directory
WORKDIR /src/YoutubeTracker.ChannelService

RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "YoutubeTracker.ChannelService.dll"]
