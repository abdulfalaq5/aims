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

# Copy package.json and install dependencies
COPY ["package.json", "package-lock.json*", "./"]
RUN npm install

# Copy gulpfile and TypeScript configs
COPY ["gulpfile.js", "tsconfig.json*", "./"]

# Copy everything else
COPY . .

# Run gulp tasks
RUN gulp

# Restore .NET dependencies
COPY ["HCML.Web.csproj", "./"]
RUN dotnet restore "HCML.Web.csproj"

# Build and publish
RUN dotnet build "HCML.Web.csproj" -c Release -o /app/build
RUN dotnet publish "HCML.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "HCML.Web.dll"]