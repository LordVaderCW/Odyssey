# Package supplied PNG artwork into Windows/Unreal resources without altering originals.
param([string]$SourceDirectory='')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$brand=Join-Path $repo 'Odyssey/Resources/Branding'
$resources=Join-Path $repo 'Unreal/OdysseySDK/Resources'
$originals=[ordered]@{
    'OdysseyMainIconFinal.png'='OdysseyIconLogo.png'
    'OdysseyMainIconFinal64.png'='OdysseyIcon64.png'
    'OdysseySDKLogoTransparentFinal.png'='OdysseySDKLogo.png'
    'OdysseyIDELogoFinalTransparent.png'='OdysseyIDELogo.png'
    'OdysseyLipSyncIconFinal.png'='OdysseyLipSyncIcon.png'
    'OdysseyLipSyncIconFinal64.png'='OdysseyLipSyncIcon64.png'
    'OdysseyLipSyncLogoTransparentFinal.png'='OdysseyLipSyncLogo.png'
    'OdysseyDNAIconFinal.png'='OdysseyDNAIcon.png'
    'OdysseyDNAIconFinal64.png'='OdysseyDNAIcon64.png'
    'OdysseyDNALogoTransparentFinal.png'='OdysseyDNALogo.png'
}
if($SourceDirectory){
    foreach($name in $originals.Keys){if(!(Test-Path -LiteralPath (Join-Path $SourceDirectory $name))){throw "Missing original artwork: $name"}}
    foreach($name in $originals.Keys){Copy-Item -LiteralPath (Join-Path $SourceDirectory $name) -Destination (Join-Path $brand $originals[$name])}
}
New-Item -ItemType Directory -Force -Path (Join-Path $resources 'Branding') | Out-Null
foreach($name in $originals.Values){Copy-Item -LiteralPath (Join-Path $brand $name) -Destination (Join-Path $resources "Branding/$name")}
$products=@(
    @('OdysseyIconLogo.png','OdysseyIcon64.png','Odyssey.ico'),
    @('OdysseyLipSyncIcon.png','OdysseyLipSyncIcon64.png','OdysseyLipSync.ico'),
    @('OdysseyDNAIcon.png','OdysseyDNAIcon64.png','OdysseyDNA.ico')
)
foreach($product in $products){
    $source=[Drawing.Bitmap]::FromFile((Join-Path $brand $product[0]))
    $small=[Drawing.Bitmap]::FromFile((Join-Path $brand $product[1]))
    try{
        $sizes=@(16,20,24,32,40,48,64,128,256)
        $frames=New-Object 'System.Collections.Generic.List[byte[]]'
        foreach($size in $sizes){
            # Preserve the artist's dedicated 64px frame byte-for-byte.
            if($size -eq 64){$frames.Add([IO.File]::ReadAllBytes((Join-Path $brand $product[1])));continue}
            $bitmap=New-Object Drawing.Bitmap($size,$size,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
            $graphics=[Drawing.Graphics]::FromImage($bitmap)
            $attributes=New-Object Drawing.Imaging.ImageAttributes
            $stream=New-Object IO.MemoryStream
            try{
                $inputImage=if($size -lt 64){$small}else{$source}
                $graphics.CompositingMode=[Drawing.Drawing2D.CompositingMode]::SourceCopy
                $graphics.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $graphics.PixelOffsetMode=[Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                $attributes.SetWrapMode([Drawing.Drawing2D.WrapMode]::TileFlipXY)
                $graphics.DrawImage($inputImage,[Drawing.Rectangle]::new(0,0,$size,$size),0,0,$inputImage.Width,$inputImage.Height,[Drawing.GraphicsUnit]::Pixel,$attributes)
                $bitmap.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
                $frames.Add($stream.ToArray())
                if($size -eq 128 -and $product[2] -eq 'Odyssey.ico'){[IO.File]::WriteAllBytes((Join-Path $resources 'Icon128.png'),$stream.ToArray())}
            }finally{$stream.Dispose();$attributes.Dispose();$graphics.Dispose();$bitmap.Dispose()}
        }
        $file=[IO.File]::Create((Join-Path $brand $product[2]))
        $writer=New-Object IO.BinaryWriter($file)
        try{
            $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Count)
            $offset=6+16*$sizes.Count
            for($i=0;$i -lt $sizes.Count;$i++){
                $dimension=if($sizes[$i] -eq 256){0}else{$sizes[$i]}
                $writer.Write([byte]$dimension);$writer.Write([byte]$dimension)
                $writer.Write([byte]0);$writer.Write([byte]0);$writer.Write([uint16]1);$writer.Write([uint16]32)
                $writer.Write([uint32]$frames[$i].Length);$writer.Write([uint32]$offset);$offset+=$frames[$i].Length
            }
            foreach($frame in $frames){$writer.Write([byte[]]$frame)}
        }finally{$writer.Dispose();$file.Dispose()}
    }finally{$small.Dispose();$source.Dispose()}
    Copy-Item -LiteralPath (Join-Path $brand $product[2]) -Destination (Join-Path $resources ('Branding/'+$product[2]))
}
'Updated SDK, IDE, LipSync and DNA icons and transparent wordmarks.'
