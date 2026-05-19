FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["HR.API/HR.API.csproj", "HR.API/"]
COPY ["HR.Core/HR.Core.csproj", "HR.Core/"]
COPY ["HR.Data/HR.Data.csproj", "HR.Data/"]
RUN dotnet restore "HR.API/HR.API.csproj"
COPY . .
WORKDIR "/src/HR.API"
RUN dotnet build "HR.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HR.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HR.API.dll"]