FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Atlas.sln", "./"]
COPY ["src/Domain/Atlas.Domain.csproj", "src/Domain/"]
COPY ["src/Application/Atlas.Application.csproj", "src/Application/"]
COPY ["src/Infrastructure/Atlas.Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/API/Atlas.API.csproj", "src/API/"]

RUN dotnet restore "Atlas.sln"

COPY . .
WORKDIR "/src/src/API"
RUN dotnet build "Atlas.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish "Atlas.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Atlas.API.dll"]
