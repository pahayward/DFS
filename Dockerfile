# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DFS/DFS.csproj DFS/
RUN dotnet restore DFS/DFS.csproj
COPY DFS/ DFS/
RUN dotnet publish DFS/DFS.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY DFSTesta/countries.json ./countries.json
ENV ASPNETCORE_HTTP_PORTS=8080 \
    CityDataFile=countries.json
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "DFS.dll"]
