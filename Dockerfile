# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY LMOrders.sln ./
COPY LMOrders.API/LMOrders.API.csproj LMOrders.API/
COPY LMOrders.Application/LMOrders.Application.csproj LMOrders.Application/
COPY LMOrders.Domain/LMOrders.Domain.csproj LMOrders.Domain/
COPY LMOrders.Infrastructure/LMOrders.Infrastructure.csproj LMOrders.Infrastructure/
COPY LMOrders.Tests/LMOrders.Tests.csproj LMOrders.Tests/

# Restore dependencies
RUN dotnet restore

# Copy all source code
COPY . .

# Build the API project
WORKDIR /src/LMOrders.API
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LMOrders.API.dll"]
