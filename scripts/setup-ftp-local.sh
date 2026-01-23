#!/bin/bash
# Helper script untuk setup FTP lokal testing
# Script ini akan membantu setup directory FTP lokal dan copy file CSV
#
# Penggunaan:
#   ./scripts/setup-ftp-local.sh [csv_file_path] [ftp_directory]

CSV_FILE="${1:-/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv}"
FTP_DIR="${2:-/Users/falaqmsi/Documents/freelance/ftp-test}"

# Warna untuk output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

echo "=========================================="
echo "  Setup FTP Lokal untuk Testing"
echo "=========================================="
echo ""

# Validasi file CSV
if [ ! -f "$CSV_FILE" ]; then
  echo -e "${RED}❌ File CSV tidak ditemukan: $CSV_FILE${NC}"
  exit 1
fi

# Buat directory FTP lokal
echo -e "${YELLOW}📁 Membuat directory FTP lokal...${NC}"
mkdir -p "$FTP_DIR"
if [ $? -eq 0 ]; then
  echo -e "${GREEN}✅ Directory dibuat: $FTP_DIR${NC}"
else
  echo -e "${RED}❌ Gagal membuat directory${NC}"
  exit 1
fi

# Generate nama file sesuai pattern HM02-YYYYMMDD-STATUS.csv
FILENAME=$(basename "$CSV_FILE")
DATE_PART=$(date +%Y%m01)  # Format: YYYYMMDD (default: tanggal 1 bulan ini)
NEW_FILENAME="HM02-${DATE_PART}-DEV.csv"

# Copy file ke directory FTP lokal
echo ""
echo -e "${YELLOW}📋 Copy file CSV...${NC}"
cp "$CSV_FILE" "$FTP_DIR/$NEW_FILENAME"
if [ $? -eq 0 ]; then
  echo -e "${GREEN}✅ File di-copy: $FTP_DIR/$NEW_FILENAME${NC}"
else
  echo -e "${RED}❌ Gagal copy file${NC}"
  exit 1
fi

# Tampilkan konfigurasi yang perlu ditambahkan ke appsettings.Development.json
echo ""
echo -e "${BLUE}════════════════════════════════════${NC}"
echo -e "${BLUE}📝 Konfigurasi untuk appsettings.Development.json:${NC}"
echo -e "${BLUE}════════════════════════════════════${NC}"
echo ""
cat << EOF
{
  "Ftp": {
    "Url": "file://localhost",
    "UserName": "dummy",
    "Password": "dummy",
    "DirectoryPath": "INBOUND",
    "ImportDirectoryPath": "$FTP_DIR"
  }
}
EOF

echo ""
echo -e "${BLUE}════════════════════════════════════${NC}"
echo ""
echo -e "${GREEN}✅ Setup selesai!${NC}"
echo ""
echo -e "${YELLOW}Langkah selanjutnya:${NC}"
echo "  1. Edit HCML.Web/appsettings.Development.json"
echo "  2. Tambahkan/update konfigurasi Ftp seperti di atas"
echo "  3. Jalankan: ./scripts/test-ftp-local.sh"
echo "  4. Atau trigger via endpoint: POST /WorkPack/ImportSapNotificationAsync?readAllFiles=true"
echo ""
echo -e "${YELLOW}File yang sudah disiapkan:${NC}"
echo "  📄 $FTP_DIR/$NEW_FILENAME"
echo ""

