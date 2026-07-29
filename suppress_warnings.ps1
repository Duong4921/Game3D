$dir = "D:\UnityProjects\Game3D\Assets\HoneyFramework"
Get-ChildItem -Path $dir -Filter *.cs -Recurse | ForEach-Object {
    $c = Get-Content $_.FullName -Raw
    if ($c -notmatch "#pragma warning disable 0618") {
        Set-Content -Path $_.FullName -Value ("#pragma warning disable 0618`r`n" + $c)
    }
}
Write-Host "Done!"
