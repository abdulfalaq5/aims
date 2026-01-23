#!/bin/bash
# Script untuk menjalankan migration SQL ke database SQL Server
# 
# Penggunaan:
#   ./scripts/run-migration.sh [connection_string]
#
# Contoh:
#   ./scripts/run-migration.sh "Server=localhost;Database=aims;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"

SQL_FILE="${1:-SCRIPTS_ADD_ALL_SAP_V2_COLUMNS.sql}"
CONNECTION_STRING="${2:-Server=host.docker.internal,1434;Database=aims;User Id=sa;Password=Kia2020%;TrustServerCertificate=True;}"

# Warna untuk output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo "=========================================="
echo "  Menjalankan Migration SQL"
echo "=========================================="
echo ""

if [ ! -f "$SQL_FILE" ]; then
  echo -e "${RED}❌ File SQL tidak ditemukan: $SQL_FILE${NC}"
  exit 1
fi

echo -e "${YELLOW}📄 File SQL:${NC} $SQL_FILE"
echo -e "${YELLOW}🔗 Connection:${NC} ${CONNECTION_STRING:0:50}..."
echo ""
echo -e "${YELLOW}⚠️  Catatan:${NC}"
echo "   Script ini memerlukan sqlcmd atau akses ke SQL Server."
echo "   Jika tidak ada sqlcmd, jalankan script SQL secara manual di SSMS atau Azure Data Studio."
echo ""
read -p "Tekan Enter untuk melanjutkan atau Ctrl+C untuk batal..."

# Cek apakah sqlcmd tersedia
if command -v sqlcmd &> /dev/null; then
  echo ""
  echo -e "${GREEN}⏳ Menjalankan migration dengan sqlcmd...${NC}"
  echo ""
  
  sqlcmd -S "$(echo $CONNECTION_STRING | grep -oP 'Server=\K[^;]+')" \
         -d "$(echo $CONNECTION_STRING | grep -oP 'Database=\K[^;]+')" \
         -U "$(echo $CONNECTION_STRING | grep -oP 'User Id=\K[^;]+')" \
         -P "$(echo $CONNECTION_STRING | grep -oP 'Password=\K[^;]+')" \
         -i "$SQL_FILE" \
         -C
  
  if [ $? -eq 0 ]; then
    echo ""
    echo -e "${GREEN}✅ Migration berhasil!${NC}"
  else
    echo ""
    echo -e "${RED}❌ Migration gagal!${NC}"
    echo ""
    echo -e "${YELLOW}💡 Alternatif:${NC}"
    echo "   Jalankan script SQL secara manual:"
    echo "   1. Buka SQL Server Management Studio (SSMS)"
    echo "   2. Connect ke database"
    echo "   3. Buka file: $SQL_FILE"
    echo "   4. Jalankan script (F5)"
    exit 1
  fi
else
  echo ""
  echo -e "${YELLOW}⚠️  sqlcmd tidak ditemukan.${NC}"
  echo ""
  echo -e "${YELLOW}📝 Instruksi Manual:${NC}"
  echo ""
  echo "1. Buka SQL Server Management Studio (SSMS) atau Azure Data Studio"
  echo "2. Connect ke database dengan connection string:"
  echo "   $CONNECTION_STRING"
  echo "3. Buka file SQL: $SQL_FILE"
  echo "4. Jalankan seluruh script (F5 atau Execute)"
  echo "5. Verifikasi hasil di bagian akhir script"
  echo ""
  echo -e "${GREEN}✅ Setelah migration selesai, test lagi endpoint ImportCsvFromSapV2${NC}"
fi

echo ""

