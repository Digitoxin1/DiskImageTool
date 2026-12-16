# Run with Windows PowerShell after building Debug.
$ErrorActionPreference = 'Stop'
[void][Reflection.Assembly]::LoadFrom((Resolve-Path "$PSScriptRoot/../DiskImageTool/bin/Debug/DiskImageTool.exe").Path)
$reader = [DiskImageTool.ImageFormats.DiskDupe.DiskDupeIMImage]
if ([DiskImageTool.FloppyImageFormats]::AllFileExtensions -notcontains '.ddi' -or
    [DiskImageTool.FloppyImageFormats]::BasicSectorFileExtensionsSave -contains '.ddi') { throw 'DDI filters' }

foreach ($version in 0..3) {
    $data = [byte[]]::new(3 * 4096)
    ([byte[]](73,77,0,$version)).CopyTo($data,0)
    $data[10] = 6
    ([byte[]](1,2,0,0,0,1, 1,1,0,0,0,1, 2,229)).CopyTo($data,100)
    $data[4096] = 42
    $data[8192] = 55
    # Independent bitwise CRC vectors. The extra byte tests the table length change.
    $data[1386] = 1
    if ($version -gt 0) {
        ([byte[]](245,164,90,217)).CopyTo($data,1066)
        ([byte[]](4,159)).CopyTo($data,1388)
    }
    if ($version -eq 2) { ([byte[]](239,218)).CopyTo($data,1902) }
    if ($version -eq 3) {
        ([byte[]](174,171)).CopyTo($data,1070)
        ([byte[]](234,107)).CopyTo($data,1388)
        ([byte[]](137,38)).CopyTo($data,1902)
    }
    $image = $reader::Load($data)
    $fill = if ($version -eq 3) { 229 } else { 246 }
    if (!$image -or $image.ImageType -ne 'DiskDupeIM' -or $image.Length -ne 327680 -or
        $image.GetByte(0) -ne 55 -or $image.GetByte(4096) -ne 42 -or $image.GetByte(12287) -ne $fill -or
        $image.GetByte(12288) -ne 246 -or $image.OmittedTracks.Count -ne 77) { throw "IM version $version" }
    if ($version -gt 0) {
        foreach ($offset in 4096,1388,1902) {
            if ($version -eq 1 -and $offset -eq 1902) { continue }
            $bad = $data.Clone()
            $bad[$offset] = $bad[$offset] -bxor 1
            if ($reader::Load($bad)) { throw "Accepted corruption at $offset" }
        }
    }
}
$data[3] = 0
$data[101] = 0
if ($reader::Load($data).GetByte(0) -ne 42) { throw 'Sequential IM' }
$data[101] = 3
if ($reader::Load($data)) { throw 'Invalid slot' }
$io = $reader.Assembly.GetType('DiskImageTool.ImageIO')
if ($io::GetImageTypeFromHeader($data) -ne 'DiskDupeIM') { throw 'IM detection' }
if ($io::GetImageTypeFromHeader([Text.Encoding]::ASCII.GetBytes('IMD test')) -ne 'IMDImage') { throw 'IMD detection' }
foreach ($type in 0..6) {
    $size = @(4608,4608,7680,4608,9216,18432,4096)[$type]
    $data = [byte[]]::new($size)
    $data[0] = 73
    $data[1] = 77
    $data[10] = $type
    if ($reader::Load($data).Length -ne (1024 * @(360,360,1200,720,1440,2880,320)[$type])) { throw "Geometry $type" }
    if ($reader::Load($data + [byte]0)) { throw 'Partial slot' }
}
$data[0] = 74
if (!$reader::Load($data).Sequential) { throw 'JM detection' }
[Text.Encoding]::ASCII.GetBytes("MSD Image Version 1 $([char]26)").CopyTo($data,0)
if ($reader::Load($data)) { throw 'MSD' }
'DiskDupe IM tests passed'
