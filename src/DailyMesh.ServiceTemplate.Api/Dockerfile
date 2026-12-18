FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["src/DailyMesh.ServiceTemplate.Api/DailyMesh.ServiceTemplate.Api.csproj", "src/DailyMesh.ServiceTemplate.Api/"]

RUN dotnet restore "src/DailyMesh.ServiceTemplate.Api/DailyMesh.ServiceTemplate.Api.csproj"

COPY . .

WORKDIR /src/src/DailyMesh.ServiceTemplate.Api

RUN dotnet publish \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "DailyMesh.ServiceTemplate.Api.dll"]