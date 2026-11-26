
# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["ComunaLB/ComunaLB.csproj", "ComunaLB/"]
COPY ["LaBravaService/LaBravaService.csproj", "LaBravaService/"]

RUN dotnet restore "ComunaLB/ComunaLB.csproj"

COPY . .

WORKDIR /src/ComunaLB

RUN dotnet publish "ComunaLB.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "ComunaLB.dll"]
