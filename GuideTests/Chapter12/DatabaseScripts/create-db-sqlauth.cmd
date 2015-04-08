@echo off

echo "Creating database USECASE 1"
echo "Using SQL Server authentication"

sqlcmd -U sa -i DDL.sql

pause
