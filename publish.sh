#!/bin/bash
# publish.sh - Helper script to publish both the App and the Service

echo "Publishing SimpleWinUI..."
cd SimpleWinUI
dotnet publish -c Release -r win-x64 --self-contained false
if [ $? -ne 0 ]; then
    echo "Failed to publish SimpleWinUI."
    exit 1
fi
cd ..

echo "Publishing SimpleWinUIService..."
cd SimpleWinUIService
dotnet publish -c Release -r win-x64 --self-contained false
if [ $? -ne 0 ]; then
    echo "Failed to publish SimpleWinUIService."
    exit 1
fi
cd ..

echo "Publishing completed successfully."
echo "You can now compile the Inno Setup script (Setup.iss) in SimpleWinUI."
