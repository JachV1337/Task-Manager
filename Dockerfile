FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["Task_Manager.API/Task_Manager.API.csproj", "Task_Manager.API/"]
COPY ["Task-Manager.Core/Task-Manager.Core.csproj", "Task-Manager.Core/"]
COPY ["Task-Manager.Infrastructure/Task-Manager.Infrastructure.csproj", "Task-Manager.Infrastructure/"]

RUN dotnet restore "Task_Manager.API/Task_Manager.API.csproj"

COPY . .

RUN dotnet publish "Task_Manager.API/Task_Manager.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "Task_Manager.API.dll"]