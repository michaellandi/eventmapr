FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env

WORKDIR /app
COPY . ./

RUN dotnet restore EventMapr.csproj
RUN dotnet publish EventMapr.csproj -c Release -o out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app
COPY --from=build-env /app/out .

ENV ASPNETCORE_URLS=http://0.0.0.0:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "EventMapr.dll"]
