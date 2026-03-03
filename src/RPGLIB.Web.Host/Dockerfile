FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/RPGLIB.Web.Host/RPGLIB.Web.Host.csproj", "src/RPGLIB.Web.Host/"]
COPY ["src/RPGLIB.Web.Core/RPGLIB.Web.Core.csproj", "src/RPGLIB.Web.Core/"]
COPY ["src/RPGLIB.Application/RPGLIB.Application.csproj", "src/RPGLIB.Application/"]
COPY ["src/RPGLIB.Core/RPGLIB.Core.csproj", "src/RPGLIB.Core/"]
COPY ["src/RPGLIB.EntityFrameworkCore/RPGLIB.EntityFrameworkCore.csproj", "src/RPGLIB.EntityFrameworkCore/"]
WORKDIR "/src/src/RPGLIB.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/RPGLIB.Web.Host", "src/RPGLIB.Web.Host"]
COPY ["src/RPGLIB.Web.Core", "src/RPGLIB.Web.Core"]
COPY ["src/RPGLIB.Application", "src/RPGLIB.Application"]
COPY ["src/RPGLIB.Core", "src/RPGLIB.Core"]
COPY ["src/RPGLIB.EntityFrameworkCore", "src/RPGLIB.EntityFrameworkCore"]
WORKDIR "/src/src/RPGLIB.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "RPGLIB.Web.Host.dll"]
