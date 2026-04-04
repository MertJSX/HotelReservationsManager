# Use the official .NET 10.0 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["HotelReservationsManager.csproj", "./"]
RUN dotnet restore "HotelReservationsManager.csproj"

# Copy the rest of the source code
COPY . .

# Build the application
RUN dotnet build "HotelReservationsManager.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "HotelReservationsManager.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the official .NET 10.0 Runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose the application port
EXPOSE 3000

# Set environment variables
ENV ASPNETCORE_URLS=http://+:3000
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Entry point for the application
ENTRYPOINT ["dotnet", "HotelReservationsManager.dll"]
