$ErrorActionPreference = 'Stop'
$TenGoc = 'QLThietBiPhongMay'
$TenCSDL = 'QLThietBiPhongMay_Demo'

function New-ChuoiKetNoi([string]$MayChu, [string]$CSDL, [int]$ThoiGian) {
    return "Data Source=$MayChu;Initial Catalog=$CSDL;Integrated Security=True;Connect Timeout=$ThoiGian"
}

function Get-DanhSachMayChu {
    $ds = New-Object System.Collections.ArrayList
    try {
        $ten = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server' -ErrorAction Stop).InstalledInstances
        foreach ($t in $ten) {
            if ($t -eq 'MSSQLSERVER') { [void]$ds.Add('.') } else { [void]$ds.Add(".\$t") }
        }
    } catch { }
    foreach ($t in @('.', '.\SQLEXPRESS')) { if (-not $ds.Contains($t)) { [void]$ds.Add($t) } }
    [void]$ds.Add('(localdb)\MSSQLLocalDB')
    return $ds.ToArray()
}

function Get-GiaTri([string]$ChuoiKetNoi, [string]$Lenh) {
    $cn = New-Object System.Data.SqlClient.SqlConnection $ChuoiKetNoi
    try {
        $cn.Open()
        $cmd = $cn.CreateCommand()
        $cmd.CommandText = $Lenh
        return $cmd.ExecuteScalar()
    } finally { $cn.Dispose() }
}

function Find-MayChu {
    foreach ($m in Get-DanhSachMayChu) {
        $cho = 4
        if ($m -like '(localdb)*') { $cho = 30 }
        Write-Host "  Thử kết nối $m ..."
        try {
            $kq = [string](Get-GiaTri (New-ChuoiKetNoi $m 'master' $cho) "SELECT CAST(SERVERPROPERTY('ProductVersion') AS VARCHAR(30)) + '|' + CAST(ISNULL(HAS_PERMS_BY_NAME(NULL, NULL, 'CREATE ANY DATABASE'), 0) AS VARCHAR(1))")
            $phan = $kq.Split('|')
            $ban = [int]$phan[0].Split('.')[0]
            if ($ban -ge 13 -and $phan[1] -eq '1') { return [pscustomobject]@{ Ten = $m; Ban = $ban } }
            Write-Host "    Bỏ qua: phiên bản quá cũ hoặc không có quyền tạo cơ sở dữ liệu."
        } catch { }
    }
    return $null
}

function Get-CacDoanLenh([string]$NoiDung, [int]$Ban) {
    $sql = $NoiDung.Replace($TenGoc, $TenCSDL)
    if ($Ban -lt 14) { $sql = $sql -replace '(?im)^\s*ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE.*$', '' }
    return @([regex]::Split($sql, '(?im)^[ \t]*GO[ \t]*\r?$') | Where-Object { $_.Trim() -ne '' })
}

function New-CSDL([string]$MayChu, [int]$Ban, [string]$TepSql) {
    $doan = Get-CacDoanLenh ([System.IO.File]::ReadAllText($TepSql, [System.Text.Encoding]::UTF8)) $Ban
    [System.Data.SqlClient.SqlConnection]::ClearAllPools()
    $cn = New-Object System.Data.SqlClient.SqlConnection (New-ChuoiKetNoi $MayChu 'master' 30)
    try {
        $cn.Open()
        foreach ($d in $doan) {
            $cmd = $cn.CreateCommand()
            $cmd.CommandTimeout = 120
            $cmd.CommandText = $d
            [void]$cmd.ExecuteNonQuery()
        }
    } finally { $cn.Dispose() }
}

function Set-CauHinh([string]$TepCauHinh, [string]$ChuoiKetNoi) {
    $xml = New-Object System.Xml.XmlDocument
    $xml.PreserveWhitespace = $true
    $xml.Load($TepCauHinh)
    $nut = $xml.SelectSingleNode("/configuration/connectionStrings/add[@name='QLTB']")
    if ($null -eq $nut) { throw 'Không tìm thấy chuỗi kết nối QLTB trong tệp cấu hình.' }
    $nut.SetAttribute('connectionString', $ChuoiKetNoi)
    $xml.Save($TepCauHinh)
}

function Start-ChayThu {
    $exe = Join-Path $PSScriptRoot 'QLTB.GUI.exe'
    if (-not (Test-Path -LiteralPath $exe)) { throw 'Thiếu tệp QLTB.GUI.exe. Hãy giải nén toàn bộ tệp zip rồi chạy lại.' }
    try { Get-ChildItem -LiteralPath $PSScriptRoot -Recurse -File | Unblock-File } catch { }

    Write-Host '1. Tìm SQL Server trên máy'
    $may = Find-MayChu
    if ($null -eq $may) {
        Write-Host ''
        Write-Host 'Không tìm thấy SQL Server 2016 trở lên trên máy này.' -ForegroundColor Yellow
        Write-Host 'Hãy cài SQL Server Express (miễn phí, chọn kiểu Basic) rồi chạy lại ChayThu.bat:'
        Write-Host 'https://www.microsoft.com/sql-server/sql-server-downloads'
        return
    }
    Write-Host "   Dùng $($may.Ten)" -ForegroundColor Green

    Write-Host '2. Chuẩn bị cơ sở dữ liệu mẫu'
    $master = New-ChuoiKetNoi $may.Ten 'master' 30
    $co = [int](Get-GiaTri $master "SELECT CASE WHEN OBJECT_ID(N'$TenCSDL.dbo.LichSuDieuChuyen') IS NULL THEN 0 ELSE 1 END")
    $tao = $true
    if ($co -eq 1) {
        $tl = Read-Host '   Đã có dữ liệu từ lần chạy trước. Nhấn Enter để dùng tiếp, gõ T để tạo lại từ đầu'
        $tao = ($tl.Trim().ToUpper() -eq 'T')
    }
    if ($tao) { New-CSDL $may.Ten $may.Ban (Join-Path $PSScriptRoot "$TenGoc.sql") }
    $so = Get-GiaTri (New-ChuoiKetNoi $may.Ten $TenCSDL 30) 'SELECT COUNT(*) FROM ThietBi WHERE NgayXoa IS NULL'
    Write-Host "   Sẵn sàng: $so thiết bị trong cơ sở dữ liệu $TenCSDL" -ForegroundColor Green

    Write-Host '3. Mở phần mềm'
    Set-CauHinh "$exe.config" (New-ChuoiKetNoi $may.Ten $TenCSDL 30)
    Start-Process -FilePath $exe -WorkingDirectory $PSScriptRoot
    Write-Host ''
    Write-Host 'Quản trị viên: admin / Admin@123'
    Write-Host 'Kỹ thuật viên: ktv.binh / Ktv@12345'
}

if ($MyInvocation.InvocationName -ne '.') {
    try { Start-ChayThu } catch {
        Write-Host ''
        Write-Host "Lỗi: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host ''
    [void](Read-Host 'Nhấn Enter để đóng cửa sổ này')
}
