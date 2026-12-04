FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY ["./Web/Parbad.Sample.Angular/", "./Web/Parbad.Sample.Angular/"]
COPY ["./Shared/", "./Shared/"]

RUN dotnet publish -c Release -o /publish "./Web/Parbad.Sample.Angular/Parbad.Sample.Angular.csproj"

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=build /publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Parbad.Sample.Angular.dll"]
