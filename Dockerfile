FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY ChessSite.slnx ./
COPY src/Chess.Engine/Chess.Engine.csproj src/Chess.Engine/
COPY src/Chess.Web/Chess.Web.csproj src/Chess.Web/
COPY src/Chess.Tests/Chess.Tests.csproj src/Chess.Tests/
RUN dotnet restore src/Chess.Web/Chess.Web.csproj
COPY src/ src/
RUN dotnet publish src/Chess.Web/Chess.Web.csproj -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Chess.Web.dll"]
