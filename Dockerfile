FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/HSoft.SurfllarSchool.Domain/HSoft.SurfllarSchool.Domain.csproj src/HSoft.SurfllarSchool.Domain/
COPY src/HSoft.SurfllarSchool.Application/HSoft.SurfllarSchool.Application.csproj src/HSoft.SurfllarSchool.Application/
COPY src/HSoft.SurfllarSchool.Persistence/HSoft.SurfllarSchool.Persistence.csproj src/HSoft.SurfllarSchool.Persistence/
COPY src/HSoft.SurfllarSchool.Api/HSoft.SurfllarSchool.Api.csproj src/HSoft.SurfllarSchool.Api/

RUN dotnet restore src/HSoft.SurfllarSchool.Api/HSoft.SurfllarSchool.Api.csproj

COPY . .
RUN dotnet publish src/HSoft.SurfllarSchool.Api/HSoft.SurfllarSchool.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/storage/attachments /app/storage/monitors /app/storage/students && chown -R $APP_UID:$APP_UID /app/storage

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./

USER $APP_UID

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HSoft.SurfllarSchool.Api.dll"]
