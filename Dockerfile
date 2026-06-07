FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Backend/TravelBooker.Api/TravelBooker.Api.csproj src/Backend/TravelBooker.Api/
COPY src/Backend/TravelBooker.Application/TravelBooker.Application.csproj src/Backend/TravelBooker.Application/
COPY src/Backend/TravelBooker.Infrastructure/TravelBooker.Infrastructure.csproj src/Backend/TravelBooker.Infrastructure/
COPY src/Backend/TravelBooker.Domain/TravelBooker.Domain.csproj src/Backend/TravelBooker.Domain/

RUN dotnet restore src/Backend/TravelBooker.Api/TravelBooker.Api.csproj

COPY . .
RUN dotnet publish src/Backend/TravelBooker.Api/TravelBooker.Api.csproj -c Release -o /app/publish --no-restore

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "TravelBooker.Api.dll"]
