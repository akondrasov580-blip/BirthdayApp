@echo off
chcp 65001 >nul
title Поздравлятор
mode con: cols=90 lines=40
dotnet run --project BirthdayApp\BirthdayApp.csproj
