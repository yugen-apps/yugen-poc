# Cheat Sheet

## Hard Links & Junctions (CMD)

mklink /h "%APPDATA%\Microsoft\UserSecrets\poc-dentity-blazor\secrets.json" "%USERPROFILE%\OneDrive\Dev\UserSecrets\poc-dentity-blazor\secrets.json"

mklink /J "%APPDATA%\Microsoft\UserSecrets" "%USERPROFILE%\OneDrive\Dev\UserSecrets"

## Dotnet Tools

> dotnet tool install --global dotnet-ef --version 10.*

> dotnet tool install --global dotnet-depends

> dotnet tool install --global DNT

> dotnet tool install --global docfx

> dotnet tool install --global DocFxTocGenerator

## Dotnet Templates

> dotnet new install MudBlazor.Templates

> dotnet new install Microsoft.WindowsAppSDK.WinUI.CSharp.Templates

## CLI Tools

https://github.com/microsoft/msstore-cli

> winget install "Microsoft Store Developer CLI"

https://learn.microsoft.com/en-us/powershell/scripting/install/install-powershell-on-windows

> winget install Microsoft.PowerShell

https://learn.microsoft.com/en-us/cli/azure/install-azure-cli-windows

> winget install Microsoft.AzureCLI

## Docker Desktop Extensions

- Kanvas 

## Dev Tools

https://winget.tech/

> winget install -e --id Mirantis.Lens

> winget install -e --id Freelensapp.Freelens

> winget install -e --id riok.Kreya
