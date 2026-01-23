#!/bin/bash
# Test Sync SAP Notification dengan FTP Lokal (Simulasi FTP tanpa server)
# File CSV akan dibaca dari directory lokal yang dikonfigurasi di appsettings.Development.json
#
# Penggunaan:
#   1. Setup FTP lokal di appsettings.Development.json (ImportDirectoryPath ke directory lokal)
#   2. Copy file CSV ke directory tersebut dengan nama HM02-YYYYMMDD-STATUS.csv
#   3. Jalankan: ./scripts/test-ftp-local.sh
#   4. Buka http://localhost:5001/ReliabilityStatus untuk melihat data

BASE_URL="${1:-http://localhost:5001}"
READ_ALL_FILES="${2:-true}"

# Warna untuk output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo "=========================================="
echo "  Test Sync SAP Notification (FTP Lokal)"
echo "=========================================="
echo ""

echo -e "${YELLOW}🌐 Base URL:${NC} $BASE_URL"
echo -e "${YELLOW}🔗 Endpoint:${NC} $BASE_URL/WorkPack/ImportSapNotificationAsync"
echo -e "${YELLOW}📁 Read All Files:${NC} $READ_ALL_FILES"
echo ""
echo -e "${YELLOW}⚠️  Pastikan:${NC}"
echo "   1. FTP.Url di appsettings.Development.json TIDAK dimulai dengan 'ftp://'"
echo "   2. FTP.ImportDirectoryPath mengarah ke directory lokal"
echo "   3. File CSV sudah di-copy ke directory tersebut dengan nama HM02-YYYYMMDD-STATUS.csv"
echo ""
read -p "Tekan Enter untuk melanjutkan atau Ctrl+C untuk batal..."

echo ""
echo -e "${GREEN}⏳ Memanggil endpoint...${NC}"
echo ""

# Call endpoint
HTTP_CODE=$(curl -s -o /tmp/ftp-local-response.json -w "%{http_code}" -X POST "$BASE_URL/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=$READ_ALL_FILES")

# Tampilkan response
if [ -f /tmp/ftp-local-response.json ]; then
  cat /tmp/ftp-local-response.json
  rm /tmp/ftp-local-response.json
fi

echo ""
echo "----------------------------------------"
if [ "$HTTP_CODE" -eq 200 ]; then
  echo -e "${GREEN}✅ HTTP Status: $HTTP_CODE (Success)${NC}"
else
  echo -e "${RED}❌ HTTP Status: $HTTP_CODE (Error)${NC}"
fi
echo "----------------------------------------"
echo ""
echo -e "${GREEN}📊 Selesai! Buka browser ke:${NC}"
echo "   $BASE_URL/ReliabilityStatus"
echo ""
echo -e "${YELLOW}💡 Tips:${NC}"
echo "   - Cek log aplikasi untuk detail proses import"
echo "   - Cek database tabel SapNotifications untuk verifikasi data"
echo "   - Cek tabel SyncOperation untuk melihat history sync"
echo ""

