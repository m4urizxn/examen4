FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MvcCampeonato/MvcCampeonato.csproj MvcCampeonato/
RUN dotnet restore MvcCampeonato/MvcCampeonato.csproj
COPY . .
RUN dotnet publish MvcCampeonato/MvcCampeonato.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000}
ENTRYPOINT ["dotnet", "MvcCampeonato.dll"]
