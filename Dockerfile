FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MoneyApp.sln ./
COPY src/MoneyApp.Api/MoneyApp.Api.csproj src/MoneyApp.Api/
RUN dotnet restore src/MoneyApp.Api/MoneyApp.Api.csproj
COPY . ./
RUN dotnet publish src/MoneyApp.Api/MoneyApp.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MoneyApp.Api.dll"]
