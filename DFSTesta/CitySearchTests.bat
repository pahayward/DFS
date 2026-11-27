@echo off
rem Curl smoke tests for the City search API.
rem Usage: CitySearchTests.bat [baseUrl]   (default http://localhost:5147, use http://localhost:8080 for Docker)
rem Each test checks for HTTP 200 and that the returned city ids match the expected set.

setlocal EnableDelayedExpansion

rem This is setup for docker on port 8080 

set "BASE_URL=%~1"
if "%BASE_URL%"=="" set "BASE_URL=http://localhost:5147" 
set "BODY_FILE=%TEMP%\dfs_city_search_body.json"
set /a PASS=0
set /a FAIL=0

echo Testing %BASE_URL%/City
echo.

call :test "Paris"            "1"
call :test "PARIS"            "1"
call :test "Spanish"          "3,14,16,17,18"
call :test "EUR"              "1,2,3,4,5,6,11"
call :test "Rupee"            "21,22"
call :test "landlocked"       "10,11,22"
call :test "Northern Europe"  "6,7,8,9"
call :test "active volcano"   "4,8,19,24,30"
call :test "island nation"    "7,8,19,24,30"
call :test "Iguazu Falls"     "15,16"
call :test "machu picchu"     "17"
call :test "Amazon River"     "15"
call :test "English French"   "12"
call :test "ancient pyramids" "14,25"
call :test "Atlantis"         ""

if exist "%BODY_FILE%" del "%BODY_FILE%"

echo.
echo Passed: %PASS%  Failed: %FAIL%
if %FAIL% GTR 0 exit /b 1
exit /b 0


rem :test "searchTerm" "comma-separated expected ids (sorted)"
:test
set "SEARCH=%~1"
set "EXPECTED=%~2"
set "STATUS="
set "ACTUAL="

for /f %%s in ('curl.exe -s -G -o "%BODY_FILE%" -w "%%{http_code}" --data-urlencode "searchTerm=%SEARCH%" "%BASE_URL%/City"') do set "STATUS=%%s"

if not "%STATUS%"=="200" (
    echo FAIL  "%SEARCH%"  expected HTTP 200, got "%STATUS%"
    set /a FAIL+=1
    exit /b 0
)

for /f "delims=" %%a in ('powershell -NoProfile -Command "((Get-Content -Raw '%BODY_FILE%' | ConvertFrom-Json) | ForEach-Object { $_.id } | Sort-Object { [int]$_ }) -join ','"') do set "ACTUAL=%%a"

if "%ACTUAL%"=="%EXPECTED%" (
    echo PASS  "%SEARCH%"  ids [%ACTUAL%]
    set /a PASS+=1
) else (
    echo FAIL  "%SEARCH%"  expected [%EXPECTED%], got [%ACTUAL%]
    set /a FAIL+=1
)
exit /b 0
