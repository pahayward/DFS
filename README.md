# Test Instructions

## Running from CLI: 

Check CityDataFile location (appsettings or appsettings.development) 
from root of repo do: 

  ``cd DFS ``

  ``dotnet build ``

  Can run tests from CLI: dotnet test DFSTesta --logger "console;verbosity=detailed"

  start API: 


  ``dotnet run --project .\DFS\DFS.csproj``

  separate shell: do curl.exe "http://localhost:5147/City?searchTerm=paris" to check you get a response (data file is loaded) 
  
Run the curl tests against the running API (from repo root, in a separate shell):

  ``DFSTesta\CitySearchTests.bat http://localhost:8080 ``

  OR for API running from visual studio: 

  ``DFSTesta\CitySearchTests.bat http://localhost:5147``


## Docker instructions :- 

Run these in PowerShell from repo root

1. Start Docker Desktop

2. Build the image

``docker build -t dfs-api .``

3. Start the container

``docker rm -f dfs-api``

``docker run -d --name dfs-api -p 8080:8080 dfs-api``

4. Test it

``curl.exe "http://localhost:8080/City?searchTerm=paris"``

OR test suite (docker listening port if you have docker running): 

``DFSTesta\CitySearchTests.bat http://localhost:8080  ``


## Notes:

Claude helped review original code I wrote and build test cases (xUnit) as well as the curl batch file. 

Original version was looking for one seatch term / all tests failed!

Changed to search for multiple search terms / fix core logic - test pass 

Claude missed the fact I changed the data file name to match the spec (docker file etc)

Postman point blank refused to start on my machine and I don't have time to fix it now... hence the batch file 

Visual studio corrupted my project between reboots 

Check the batch file for which port you want to test (.\DFSTesta\CitySearchTests.bat) if you run wthout the base URL parameter 




