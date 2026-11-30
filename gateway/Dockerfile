# Build context: the gateway/ folder.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props NuGet.config .editorconfig ./
COPY EuroBridge.Gateway.Models/EuroBridge.Gateway.Models.csproj EuroBridge.Gateway.Models/
COPY EuroBridge.Gateway.Contract/EuroBridge.Gateway.Contract.csproj EuroBridge.Gateway.Contract/
COPY EuroBridge.Gateway.Interfaces/EuroBridge.Gateway.Interfaces.csproj EuroBridge.Gateway.Interfaces/
COPY EuroBridge.Gateway.Service/EuroBridge.Gateway.Service.csproj EuroBridge.Gateway.Service/
COPY EuroBridge.Gateway.Repository/EuroBridge.Gateway.Repository.csproj EuroBridge.Gateway.Repository/
COPY EuroBridge.Gateway.Api/EuroBridge.Gateway.Api.csproj EuroBridge.Gateway.Api/
RUN dotnet restore EuroBridge.Gateway.Api/EuroBridge.Gateway.Api.csproj
COPY . .
RUN dotnet publish EuroBridge.Gateway.Api/EuroBridge.Gateway.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "EuroBridge.Gateway.Api.dll"]
