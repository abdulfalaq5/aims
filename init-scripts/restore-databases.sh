#!/bin/bash
set -e

# Wait for SQL Server to be ready
sleep 30s

# Find all .bak files in the backups directory
for bakFile in /var/opt/mssql/backups/*.bak
do
    if [ -f "$bakFile" ]; then
        # Get the filename without extension
        dbName=$(basename "$bakFile" .bak)
        
        # Create restore command
        /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Password123 -Q "
        IF DB_ID('${dbName}') IS NOT NULL
        BEGIN
            ALTER DATABASE [${dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        END
        
        RESTORE DATABASE [${dbName}]
        FROM DISK = '${bakFile}'
        WITH MOVE '${dbName}' TO '/var/opt/mssql/data/${dbName}.mdf',
        MOVE '${dbName}_log' TO '/var/opt/mssql/data/${dbName}_log.ldf',
        REPLACE
        "
        
        echo "Database ${dbName} restored successfully"
    fi
done