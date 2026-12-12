# Adds the "Entity" suffix to the scaffolded entity files, overwriting the previous versions.
$ErrorActionPreference = "Stop"

$entities = Join-Path $PSScriptRoot "..\src\Backend\TravelBooker.Infrastructure\Entities"

Get-ChildItem $entities -Filter "*.cs" |
    Where-Object BaseName -notlike "*Entity" |
    Move-Item -Destination { Join-Path $_.DirectoryName "$($_.BaseName)Entity.cs" } -Force