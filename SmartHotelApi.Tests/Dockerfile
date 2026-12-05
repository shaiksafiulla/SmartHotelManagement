
FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /src

# Copy project files first
COPY SmartHotel.Domain/SmartHotel.Domain.csproj SmartHotel.Domain/
COPY SmartHotel.Application/SmartHotel.Application.csproj SmartHotel.Application/
COPY SmartHotel.Infrastructure/SmartHotel.Infrastructure.csproj SmartHotel.Infrastructure/
COPY SmartHotelApi/SmartHotelApi.csproj SmartHotelApi/
COPY SmartHotelApi.Tests/SmartHotelApi.Tests.csproj SmartHotelApi.Tests/

RUN dotnet restore SmartHotelApi.Tests/SmartHotelApi.Tests.csproj

# Copy source files
COPY SmartHotel.Domain/ SmartHotel.Domain/
COPY SmartHotel.Application/ SmartHotel.Application/
COPY SmartHotel.Infrastructure/ SmartHotel.Infrastructure/
COPY SmartHotelApi/ SmartHotelApi/
COPY SmartHotelApi.Tests/ SmartHotelApi.Tests/

WORKDIR /src/SmartHotelApi.Tests

CMD ["dotnet", "test", "SmartHotelApi.Tests.csproj", "--no-restore", "--logger", "console;verbosity=normal"]
