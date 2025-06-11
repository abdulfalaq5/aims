echo '>>> Restore Projects and Tools'
dotnet restore
dotnet tool restore
echo '>>> Build'
dotnet build --configuration Release --no-restore
echo '>>> Migrate Database'
dotnet dotnet-ef database update -p Aims.DataPersistence/Aims.DataPersistence.csproj -s HCML.Web/HCML.Web.csproj --verbose
echo '>>> Restore, Install npm and Run Gulp'
cd  HCML.Web
npm install && npm run gulp
echo '>>> Stopping kestrel-hcml'
sudo systemctl stop kestrel-hcml.service
echo '>>> Publish source to /home/demo/app/hcml/'
dotnet publish -c Release -f net6.0 -o /home/demo/app/hcml/ -r linux-x64

echo '>>> Starting kestrel-hcml'
sudo systemctl start kestrel-hcml.service

echo 'Unzip file.zip into /home/demo/app/hcml/'
unzip -o HCML.Web/files.zip -d /home/demo/app/hcml/

echo '>>> cleanup working directory'
git clean -fxd
