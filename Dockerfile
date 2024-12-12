FROM mcr.microsoft.com/dotnet/sdk:6.0 as build-env
WORKDIR /app

COPY ./ ./
RUN pwd
RUN ls
RUN dotnet restore HCML.sln


WORKDIR /app/HCML.Web
RUN dotnet publish -c Release -o out
EXPOSE 80
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build-env /app/HCML.Web/out .
ENTRYPOINT ["dotnet", "HCML.Web.dll"]