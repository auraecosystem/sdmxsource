@echo off
setlocal enabledelayedexpansion

REM Save original working directory
set "ORIGINAL_DIR=%CD%"

REM Root folder containing projects
set "ROOT=C:\Devel\sdmxsource.net"

REM Output folder
set "OUT=C:\Devel\Temp\SdmxSourcePackages"

REM NuGet local packages folder
set "NUGET_PACKAGES=C:\Users\boboc\.nuget\packages"
set "NUGET_SNAPS=C:\Users\boboc\nuget-snaps"

REM Create output folder if it doesn't exist
if not exist "%OUT%" (
    mkdir "%OUT%"
)

echo.
echo ========================
echo Starting pack process...
echo ========================
echo.

REM Loop through all subfolders
for /d %%D in ("%ROOT%\*") do (
    set "FOLDERNAME=%%~nxD"

    REM Skip folders containing 'test' (case-insensitive)
    echo !FOLDERNAME! | findstr /I "test" >nul
    if errorlevel 1 (
        echo Processing: !FOLDERNAME!
        pushd "%%D"
        
        if exist "*.csproj" (
            dotnet pack --configuration Debug --include-symbols --include-source
        )

        REM Move .nupkg and .snupkg files from bin\Debug to output
        for %%F in ("bin\Debug\*.nupkg") do (
            if exist %%F (
                echo Moving package: %%~nxF
                move /Y "%%F" "%OUT%" >nul
            )
        )

        popd
    ) else (
        echo Skipping test folder: !FOLDERNAME!
    )
)

echo.
echo ========================
echo Replacing .nupkg with .symbols.nupkg
echo ========================
echo.

pushd "%OUT%"
for %%F in (*.symbols.nupkg) do (
    set "orig=%%~nxF"
    call set "base=%%orig:.symbols=%%"
    if exist "!base!" (
        echo Deleting original: !base!
        del /f /q "!base!"
    )
    echo Renaming: !orig! → !base!
    ren "!orig!" "!base!"
)
popd

echo.
echo ========================
echo Deleting matching folders in: %NUGET_PACKAGES%
echo ========================
echo.

pushd "%OUT%"
for %%F in (*.nupkg) do (
    call :DeleteFolderFromPkgName "%%~nF"
)
REM for %%F in (*.nupkg) do (
    REM echo Calling: %%~nF
REM )

popd

echo.
echo ========================
echo Copying final .nupkg files to: %NUGET_SNAPS%
echo ========================
echo.

for %%F in ("%OUT%\*.nupkg") do (
    echo Copying: %%~nxF
    copy /Y "%%F" "%NUGET_SNAPS%" >nul
)

echo.
echo ========================
echo DONE.
echo Returned to: %ORIGINAL_DIR%
echo ========================
cd /d "%ORIGINAL_DIR%"
pause
goto :eof


:DeleteFolderFromPkgName
set "pkgfile=%~1"
set "TMP_RAWNAME="
set "foldername="

echo Validating pkgfile: [%pkgfile%]

REM Skip if it doesn't have at least 4 dot-separated tokens
for /f "tokens=1-4 delims=." %%A in ("%pkgfile%") do (
    if "%%D"=="" (
        echo Skipping unversioned package: %pkgfile%
        goto :eof
    )
)

REM Start with full input
set "TMP_RAWNAME=%pkgfile%"

REM Strip last 3 dot segments (version) manually
for /f "tokens=1-7 delims=." %%A in ("%TMP_RAWNAME%") do (
    set "TMP_RAWNAME=%%A"
    if defined TMP_RAWNAME if "%%B" neq "" set "TMP_RAWNAME=!TMP_RAWNAME!.%%B"
    if defined TMP_RAWNAME if "%%C" neq "" set "TMP_RAWNAME=!TMP_RAWNAME!.%%C"
    if defined TMP_RAWNAME if "%%D" neq "" set "TMP_RAWNAME=!TMP_RAWNAME!.%%D"
    if defined TMP_RAWNAME if "%%E" neq "" set "TMP_RAWNAME=!TMP_RAWNAME!.%%E"
)


REM Remove trailing dot if any
if "!TMP_RAWNAME:~-1!"=="." set "TMP_RAWNAME=!TMP_RAWNAME:~0,-1!"

REM Now lowercase TMP_RAWNAME into foldername
call :ToLowerCaseRaw

REM Only now is foldername valid — so we can safely use it
echo Final foldername to delete: [%foldername%]

if exist "%NUGET_PACKAGES%\%foldername%" (
    echo Deleting: %foldername%
    rmdir /s /q "%NUGET_PACKAGES%\%foldername%"
) else (
    echo Skipping (not found): %foldername%
)

goto :eof



:ToLowerCaseRaw
if not defined TMP_RAWNAME (
    echo ERROR: TMP_RAWNAME is not set
    goto :eof
)
set "result=%TMP_RAWNAME:A=a%"
set "result=%result:B=b%"
set "result=%result:C=c%"
set "result=%result:D=d%"
set "result=%result:E=e%"
set "result=%result:F=f%"
set "result=%result:G=g%"
set "result=%result:H=h%"
set "result=%result:I=i%"
set "result=%result:J=j%"
set "result=%result:K=k%"
set "result=%result:L=l%"
set "result=%result:M=m%"
set "result=%result:N=n%"
set "result=%result:O=o%"
set "result=%result:P=p%"
set "result=%result:Q=q%"
set "result=%result:R=r%"
set "result=%result:S=s%"
set "result=%result:T=t%"
set "result=%result:U=u%"
set "result=%result:V=v%"
set "result=%result:W=w%"
set "result=%result:X=x%"
set "result=%result:Y=y%"
set "result=%result:Z=z%"
set "foldername=%result%"
if not defined foldername (
    echo ERROR: foldername is empty
    goto :eof
)
goto :eof

