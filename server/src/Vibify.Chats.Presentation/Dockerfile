# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["Directory.Build.*.props", "./"]
COPY ["Directory.Build.targets", "."]
COPY ["nuget.config", "."]
COPY ["src/Vibify.Chats.Presentation/Vibify.Chats.Presentation.csproj", "src/Vibify.Chats.Presentation/"]
COPY ["src/Vibify.Chats.Application/Vibify.Chats.Application.csproj", "src/Vibify.Chats.Application/"]
COPY ["src/Vibify.Chats.Domain/Vibify.Chats.Domain.csproj", "src/Vibify.Chats.Domain/"]
COPY ["src/Vibify.Chats.Events/Vibify.Chats.Events.csproj", "src/Vibify.Chats.Events/"]
COPY ["src/Vibify.Chats.Infrastructure/Vibify.Chats.Infrastructure.csproj", "src/Vibify.Chats.Infrastructure/"]
RUN --mount=type=secret,id=vibify_packages_token,env=VIBIFY_PACKAGES_TOKEN dotnet restore "./src/Vibify.Chats.Presentation/Vibify.Chats.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Vibify.Chats.Presentation"
RUN dotnet build "./Vibify.Chats.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Chats.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Chats.Presentation.dll"]
