FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SmartForm.sln ./
COPY SmartForm.Core/ SmartForm.Core/
COPY SmartForm.Infrastructure/ SmartForm.Infrastructure/
COPY SmartForm.Api/ SmartForm.Api/
RUN dotnet restore SmartForm.Api/SmartForm.Api.csproj
RUN dotnet publish SmartForm.Api/SmartForm.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SmartForm.Api.dll"]
