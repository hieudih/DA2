$ErrorActionPreference = 'Stop'
try {
    $goc = Split-Path -Parent $PSScriptRoot
    if (-not (Test-Path -LiteralPath (Join-Path $goc 'QLThietBiPhongMay.sln'))) { throw 'Hãy đặt thư mục DongGoi vào thư mục dự án, cạnh tệp QLThietBiPhongMay.sln.' }
    $exe = @('Release', 'Debug') | ForEach-Object { Join-Path $goc "QLTB.GUI/bin/$_/QLTB.GUI.exe" } | Where-Object { Test-Path -LiteralPath $_ } | ForEach-Object { Get-Item -LiteralPath $_ } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($null -eq $exe) { throw 'Chưa có bản build. Mở Visual Studio, chọn Build > Rebuild Solution rồi chạy lại.' }
    $moi = @('QLTB.DTO', 'QLTB.DAL', 'QLTB.BLL', 'QLTB.GUI') | ForEach-Object { Get-ChildItem -LiteralPath (Join-Path $goc $_) -Recurse -File -Filter *.cs } | Where-Object { $_.FullName -notmatch '[\\/]obj[\\/]' -and $_.LastWriteTime -gt $exe.LastWriteTime }
    if ($moi) { throw "Mã nguồn đã sửa sau lần build gần nhất ($($moi[0].Name)). Hãy Rebuild Solution rồi chạy lại." }
    foreach ($t in @('ClosedXML.dll', 'zxing.dll', 'QLTB.BLL.dll', 'QLTB.DAL.dll', 'QLTB.DTO.dll', 'QLTB.GUI.exe.config')) {
        if (-not (Test-Path -LiteralPath (Join-Path $exe.DirectoryName $t))) { throw "Bản build thiếu $t. Hãy Restore NuGet Packages và Rebuild Solution." }
    }
    $tam = Join-Path ([System.IO.Path]::GetTempPath()) ('QLTB_' + [guid]::NewGuid().ToString('N'))
    $ra = Join-Path $tam 'QLTB_ChayThu'
    $app = Join-Path $ra 'App'
    [void](New-Item -ItemType Directory -Path $app)
    Get-ChildItem -LiteralPath $exe.DirectoryName | Where-Object { $_.Extension -notin @('.pdb', '.xml') } | Copy-Item -Destination $app -Recurse -Force
    Copy-Item -LiteralPath (Join-Path $goc 'Database/QLThietBiPhongMay.sql') -Destination $app
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Mau/ChayThu.ps1') -Destination $app
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Mau/ChayThu.bat') -Destination $ra
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Mau/HuongDan.txt') -Destination $ra
    Get-ChildItem -LiteralPath $ra -Recurse -File | ForEach-Object { $_.IsReadOnly = $false }
    $zip = Join-Path $PSScriptRoot 'QLTB_ChayThu.zip'
    if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
    Compress-Archive -LiteralPath $ra -DestinationPath $zip
    Remove-Item -LiteralPath $tam -Recurse -Force
    Write-Host "Đã tạo: $zip" -ForegroundColor Green
    Write-Host "Bản build lúc $($exe.LastWriteTime.ToString('dd/MM/yyyy HH:mm'))"
} catch {
    Write-Host "Lỗi: $($_.Exception.Message)" -ForegroundColor Red
}
[void](Read-Host 'Nhấn Enter để đóng')
