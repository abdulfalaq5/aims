#!/bin/bash
# Script untuk menjalankan import SAP Notification langsung dari dalam Docker container
# Menggunakan dotnet CLI untuk menjalankan import tanpa perlu HTTP endpoint

CONTAINER_NAME="aims-web-1"
CSV_FILE="/app/test-data/HM02-20250101-DEV.csv"

echo "=========================================="
echo "  Test Import SAP Notification (Docker)"
echo "=========================================="
echo ""

# Cek apakah container berjalan
if ! docker ps | grep -q "$CONTAINER_NAME"; then
  echo "❌ Container $CONTAINER_NAME tidak berjalan!"
  exit 1
fi

# Cek apakah file ada di container
if ! docker exec "$CONTAINER_NAME" test -f "$CSV_FILE"; then
  echo "❌ File tidak ditemukan di container: $CSV_FILE"
  echo ""
  echo "Pastikan file sudah di-copy ke test-data directory:"
  echo "  mkdir -p test-data"
  echo "  cp '/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv' test-data/HM02-20250101-DEV.csv"
  exit 1
fi

echo "✅ Container berjalan: $CONTAINER_NAME"
echo "✅ File ditemukan: $CSV_FILE"
echo ""
echo "⏳ Menjalankan import..."
echo ""

# Cek log sebelum import
echo "--- Log sebelum import ---"
docker logs "$CONTAINER_NAME" --tail 5
echo ""

# Jalankan import menggunakan dotnet CLI di dalam container
# Kita akan membuat script C# sederhana yang memanggil ImportFromLocalFileAsync
docker exec "$CONTAINER_NAME" bash -c "cd /app/HCML.Web && dotnet run --no-build -- import-sap-test '$CSV_FILE'" 2>&1 || {
  echo ""
  echo "⚠️  Menggunakan metode alternatif: menjalankan via HTTP endpoint..."
  echo ""
  
  # Alternatif: gunakan HTTP endpoint dengan retry
  for i in {1..3}; do
    echo "Attempt $i/3..."
    RESPONSE=$(curl -s -X POST "http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=$CSV_FILE" -w "\nHTTP_CODE:%{http_code}")
    HTTP_CODE=$(echo "$RESPONSE" | grep "HTTP_CODE" | cut -d: -f2)
    BODY=$(echo "$RESPONSE" | grep -v "HTTP_CODE")
    
    if [ "$HTTP_CODE" = "200" ]; then
      echo "✅ Success!"
      echo "$BODY"
      exit 0
    else
      echo "❌ HTTP $HTTP_CODE"
      echo "$BODY"
      if [ $i -lt 3 ]; then
        echo "Menunggu 5 detik sebelum retry..."
        sleep 5
      fi
    fi
  done
  
  echo ""
  echo "❌ Gagal setelah 3 attempt"
  echo ""
  echo "💡 Tips:"
  echo "  1. Pastikan aplikasi sudah fully started (tunggu beberapa detik)"
  echo "  2. Cek log: docker logs $CONTAINER_NAME --tail 50"
  echo "  3. Cek apakah endpoint bisa diakses: curl http://localhost:5001/"
  exit 1
}

echo ""
echo "--- Log setelah import ---"
docker logs "$CONTAINER_NAME" --tail 20 | grep -i "import\|sap\|simulate\|error" || docker logs "$CONTAINER_NAME" --tail 10

echo ""
echo "✅ Selesai! Cek hasil di:"
echo "   http://localhost:5001/ReliabilityStatus"
echo ""

