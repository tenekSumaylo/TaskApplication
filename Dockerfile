FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:9.0.302 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Backend/TaskApp.csproj", "TaskApp.Api/"]

RUN dotnet restore "Backend/TaskApp.csproj
COPY . .
WORKDIR "/src/TaskApp.Api"
RUN dotnet build "TaskApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TaskApp.Api.csproj" -c $BUILD_CONFIGURATION /app/publish /p:UseAppHost=false

FROM base as final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT [ "dotnet", "TaskApp.Api.dll" ]
