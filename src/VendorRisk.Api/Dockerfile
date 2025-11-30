FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5180

ENV ASPNETCORE_URLS=http://+:5180

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["src/VendorRisk.Api/VendorRisk.Api.csproj", "src/VendorRisk.Api/"]
RUN dotnet restore "src/VendorRisk.Api/VendorRisk.Api.csproj"
COPY . .
WORKDIR "/src/src/VendorRisk.Api"
RUN dotnet build "VendorRisk.Api.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "VendorRisk.Api.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VendorRisk.Api.dll"]
