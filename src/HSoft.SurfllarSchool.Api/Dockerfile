# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props","."]
COPY ["src/HSoft.SurfllarSchool.Api/HSoft.SurfllarSchool.Api.csproj","src/HSoft.SurfllarSchool.Api/"]
COPY ["src/HSoft.SurfllarSchool.Application/HSoft.SurfllarSchool.Application.csproj","src/HSoft.SurfllarSchool.Application/"]
COPY ["src/HSoft.SurfllarSchool.Domain/HSoft.SurfllarSchool.Domain.csproj","src/HSoft.SurfllarSchool.Domain/"]
COPY ["src/HSoft.SurfllarSchool.Persistence/HSoft.SurfllarSchool.Persistence.csproj","src/HSoft.SurfllarSchool.Persistence/"]
RUN dotnet restore "./src/HSoft.SurfllarSchool.Api/HSoft.SurfllarSchool.Api.csproj"
COPY . .
WORKDIR "/src/src/HSoft.SurfllarSchool.Api"
RUN dotnet build "./HSoft.SurfllarSchool.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HSoft.SurfllarSchool.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HSoft.SurfllarSchool.Api.dll"]