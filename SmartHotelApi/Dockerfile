
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files first for efficient NuGet restore
COPY SmartHotel.Domain/SmartHotel.Domain.csproj SmartHotel.Domain/
COPY SmartHotel.Application/SmartHotel.Application.csproj SmartHotel.Application/
COPY SmartHotel.Infrastructure/SmartHotel.Infrastructure.csproj SmartHotel.Infrastructure/
COPY SmartHotelApi/SmartHotelApi.csproj SmartHotelApi/

RUN dotnet restore SmartHotelApi/SmartHotelApi.csproj

# Copy source files
COPY SmartHotel.Domain/ SmartHotel.Domain/
COPY SmartHotel.Application/ SmartHotel.Application/
COPY SmartHotel.Infrastructure/ SmartHotel.Infrastructure/
COPY SmartHotelApi/ SmartHotelApi/

RUN dotnet publish SmartHotelApi/SmartHotelApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# PostgreSQL GSSAPI/Kerberos native dependency
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SmartHotelApi.dll"]
