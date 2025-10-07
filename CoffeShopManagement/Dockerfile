# Sử dụng SDK để build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project và restore

#C:\Users\giahu\Documents\CoffeShopManagement\CoffeeShopManagement.Api\CoffeeShopManagement.Api.csproj
COPY ["CoffeeShopManagement.Api/CoffeeShopManagement.Api.csproj", "CoffeeShopManagement.Api/"]

#C:\Users\giahu\Documents\CoffeShopManagement\CoffeeShopManagement.Application\CoffeeShopManagement.Application.csproj
COPY ["CoffeeShopManagement.Application/CoffeeShopManagement.Application.csproj", "CoffeeShopManagement.Application/"]

#C:\Users\giahu\Documents\CoffeShopManagement\CoffeeShopManagement.Infrastructure\CoffeeShopManagement.Infrastructure.csproj
COPY ["CoffeeShopManagement.Infrastructure/CoffeeShopManagement.Infrastructure.csproj", "CoffeeShopManagement.Infrastructure/"]

#C:\Users\giahu\Documents\CoffeShopManagement\CoffeeShopManagement.Domain\CoffeeShopManagement.Domain.csproj
COPY ["CoffeeShopManagement.Domain/CoffeeShopManagement.Domain.csproj", "CoffeeShopManagement.Domain/"]

RUN dotnet restore "CoffeeShopManagement.Api/CoffeeShopManagement.Api.csproj"

# Copy toàn bộ source và build
COPY . .
WORKDIR "/src/CoffeeShopManagement.Api"
RUN dotnet publish -c Release -o /app

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "CoffeeShopManagement.Api.dll"]
