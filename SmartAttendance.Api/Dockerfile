# Stage 1: Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Stage 2: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SmartAttendance.Api.csproj", "./"]
RUN dotnet restore "SmartAttendance.Api.csproj"
COPY . .
RUN dotnet publish "SmartAttendance.Api.csproj" -c Release -o /app/publish

# Stage 3: Final
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartAttendance.Api.dll"]
