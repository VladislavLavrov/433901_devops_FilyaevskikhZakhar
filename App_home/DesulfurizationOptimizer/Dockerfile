# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DesulfurizationOptimizer.csproj", "./"]
RUN dotnet restore "DesulfurizationOptimizer.csproj"
COPY . .
RUN dotnet publish "DesulfurizationOptimizer.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DesulfurizationOptimizer.dll"]
