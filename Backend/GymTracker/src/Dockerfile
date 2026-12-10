FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["GymTracker.Api/GymTracker.Api.csproj", "GymTracker.Api/"]
COPY ["GymTracker.Domain/GymTracker.Domain.csproj", "GymTracker.Domain/"]
RUN dotnet restore "GymTracker.Api/GymTracker.Api.csproj"
COPY . .
RUN dotnet publish "GymTracker.Api/GymTracker.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GymTracker.Api.dll"]