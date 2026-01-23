#!/bin/bash
# Simulasi Sync SAP Notification dari file CSV lokal (tanpa FTP)
# Hasil import akan tampil di http://localhost:5001/ReliabilityStatus
#
# Penggunaan:
#   1. Pastikan app AIMS berjalan di http://localhost:5001
#   2. Jalankan: ./scripts/simulate-sap-sync.sh
#   3. Buka http://localhost:5001/ReliabilityStatus untuk melihat data
#
# Contoh:
#   ./scripts/simulate-sap-sync.sh
#   ./scripts/simulate-sap-sync.sh "/path/to/file.csv"
#   ./scripts/simulate-sap-sync.sh "/path/to/file.csv" "http://localhost:5000"

CSV_PATH="${1:-/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv}"
BASE_URL="${2:-http://localhost:5001}"

# Warna untuk output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo "=========================================="
echo "  Simulasi Sync SAP Notification"
echo "=========================================="
echo ""

if [ ! -f "$CSV_PATH" ]; then
  echo -e "${RED}❌ File tidak ditemukan: $CSV_PATH${NC}"
  echo ""
  echo "Penggunaan: $0 [path_csv] [base_url]"
  echo ""
  echo "Contoh:"
  echo "  $0 \"/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv\""
  echo "  $0 \"/path/to/file.csv\" \"http://localhost:5000\""
  exit 1
fi

echo -e "${YELLOW}📄 File CSV:${NC} $CSV_PATH"
echo -e "${YELLOW}🌐 Base URL:${NC} $BASE_URL"
echo -e "${YELLOW}🔗 Endpoint:${NC} $BASE_URL/WorkPack/ImportSapNotificationSimulate"
echo ""
echo -e "${GREEN}⏳ Memanggil endpoint...${NC}"
echo ""

# --data-urlencode untuk filePath (handle spasi dan karakter khusus)
# -G = append data sebagai query string
HTTP_CODE=$(curl -s -o /tmp/simulate-response.json -w "%{http_code}" -G -X POST "$BASE_URL/WorkPack/ImportSapNotificationSimulate" \
  --data-urlencode "filePath=$CSV_PATH")

# Tampilkan response
if [ -f /tmp/simulate-response.json ]; then
  cat /tmp/simulate-response.json
  rm /tmp/simulate-response.json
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
echo "   - Cek log aplikasi jika ada error"
echo "   - Cek database tabel SapNotifications untuk verifikasi data"
echo ""

