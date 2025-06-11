# Base image untuk development
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build-env
WORKDIR /app

# Salin seluruh file ke dalam container
COPY ./ ./

# Restore dependencies
RUN dotnet restore HCML.sln

# Tahap build untuk publikasi (untuk produksi)
FROM build-env AS publish
WORKDIR /app/HCML.Web
RUN dotnet publish -c Release -o out

# Base image untuk runtime production
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app
COPY --from=publish /app/HCML.Web/out .

# Entry point untuk produksi
ENTRYPOINT ["dotnet", "HCML.Web.dll"]

# Development stage menggunakan SDK dan dotnet watch
FROM build-env AS dev
WORKDIR /app/HCML.Web

# Gunakan polling watcher untuk mendeteksi perubahan file
ENV DOTNET_USE_POLLING_FILE_WATCHER=1

# Expose port untuk pengembangan
EXPOSE 5001

# Jalankan aplikasi dengan dotnet watch
CMD ["dotnet", "watch", "run", "--urls=http://+:5001"]
