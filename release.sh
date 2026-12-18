#!/bin/sh

dotnet publish -c Release -r linux-x64 --self-contained -o ./dist/linux-x64
dotnet publish -c Release -r win-x64 --self-contained -o ./dist/win-x64
dotnet publish -c Release -r osx-arm64 --self-contained -o ./dist/osx-arm64
dotnet publish -c Release -r osx-x64 --self-contained -o ./dist/osx-x64
