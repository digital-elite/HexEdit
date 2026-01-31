dotnet build -c Release

dotnet publish -c Release -o ./publish -p:PublishSingleFile=true -r win-x64 --self-contained true