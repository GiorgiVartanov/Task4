FROM node:22-bookworm-slim AS css-build

WORKDIR /src

COPY package.json package-lock.json ./
RUN npm ci

COPY Styles/ Styles/
COPY Views/ Views/
COPY wwwroot/js/ wwwroot/js/

RUN npm run css:build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish

WORKDIR /src

COPY Task4.csproj ./
RUN dotnet restore Task4.csproj

COPY . ./
COPY --from=css-build /src/wwwroot/css/app.css ./wwwroot/css/app.css

RUN dotnet publish Task4.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    -p:SkipTailwindCssBuild=true

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=publish /app/publish ./

ENTRYPOINT ["dotnet", "Task4.dll"]
