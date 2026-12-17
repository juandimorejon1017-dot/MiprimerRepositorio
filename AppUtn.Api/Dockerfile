FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY AppUtn.Api/AppUtn.Api.csproj AppUtn.Api/
COPY AppUtn.Entidades/AppUtn.Entidades.csproj AppUtn.Entidades/
RUN dotnet restore AppUtn.Api/AppUtn.Api.csproj

COPY . .
WORKDIR /src/AppUtn.Api
RUN dotnet publish AppUtn.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "AppUtn.Api.dll"]
