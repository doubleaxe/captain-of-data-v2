# Captain of Data

A mod and data extractor that exports game data from Captain of Industry into JSON files.

## Setup

1. Set the `COI_ROOT` environment variable to your Captain of Industry Steam installation directory.
2. Add `%COI_ROOT%\Captain of Industry_Data\Managed` to your `PATH` environment variable.
3. Build the solution (`CaptainOfData.sln`).
4. Copy the contents of `bin\CaptainOfData\Release\net48` (`CaptainOfData.dll`, `Newtonsoft.Json.dll`, `config.json`, `Manifest.json`) to `%APPDATA%\Captain of Industry\Mods\DataExtractor`.
5. Edit `config.json` to set `OutputFolder` to the folder where the exported JSON files should be written.
