FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0.413 AS build
WORKDIR /src

# Install Node.js and npm
RUN apt-get update && \
    apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_18.x | bash - && \
    apt-get install -y nodejs && \
    npm install -g gulp-cli

# Copy the solution file and all project files first
COPY ["HCML.Web.csproj", "./"]
COPY ["package.json", "package-lock.json*", "gulpfile.js", "./"]

# Restore NuGet packages
RUN dotnet restore "HCML.Web.csproj"

# Install npm packages
RUN npm install

# Copy the rest of the source code
COPY . .

# Run gulp tasks (only if needed)
RUN npm run gulp

# Build the application
RUN dotnet build "HCML.Web.csproj" -c Release -o /app/build

# Publish the application
RUN dotnet publish "HCML.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "HCML.Web.dll"]