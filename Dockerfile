FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TravelBooker.Api/TravelBooker.Api.csproj TravelBooker.Api/
COPY TravelBooker.Application/TravelBooker.Application.csproj TravelBooker.Application/
COPY TravelBooker.Infrastructure/TravelBooker.Infrastructure.csproj TravelBooker.Infrastructure/
COPY TravelBooker.Domain/TravelBooker.Domain.csproj TravelBooker.Domain/

RUN dotnet restore TravelBooker.Api/TravelBooker.Api.csproj

COPY . .
RUN dotnet publish TravelBooker.Api/TravelBooker.Api.csproj -c Release -o /app/publish --no-restore

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "TravelBooker.Api.dll"]
