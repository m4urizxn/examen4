FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ApiCampeonato/ApiCampeonato.csproj ApiCampeonato/
RUN dotnet restore ApiCampeonato/ApiCampeonato.csproj
COPY . .
RUN dotnet publish ApiCampeonato/ApiCampeonato.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000}
ENTRYPOINT ["dotnet", "ApiCampeonato.dll"]
