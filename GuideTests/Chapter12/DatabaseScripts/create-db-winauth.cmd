@echo off

echo "Creating database USECASE 1"
echo "Using Windows Authentication"

sqlcmd -i DDL.sql

pause
