# The lettering is rasterized at import time so signs use the same glyphs on every PC.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$image=[Drawing.Bitmap]::new(1536,1200)
$g=[Drawing.Graphics]::FromImage($image)
$g.TextRenderingHint=[Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
function New-SignBrush([string]$color){
    [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($color))
}
$ink=New-SignBrush '#1c2319'
$red=New-SignBrush '#cf380e'
$white=New-SignBrush '#ffffff'
$blue=New-SignBrush '#1177d5'
$g.Clear([Drawing.ColorTranslator]::FromHtml('#ffed56'))
$g.FillRectangle($blue,0,978,1536,222)
$pen=[Drawing.Pen]::new($red,32)
$pen.LineJoin=[Drawing.Drawing2D.LineJoin]::Round
$g.DrawRectangle($pen,122,138,418,449)
function Add-SignLine($text,$brush,$left,$top,$width,$height){
    $path=[Drawing.Drawing2D.GraphicsPath]::new()
    $family=[Drawing.FontFamily]::new('MS Gothic')
    $path.AddString($text,$family,0,240,[Drawing.PointF]::new(0,0),[Drawing.StringFormat]::GenericTypographic)
    $bounds=$path.GetBounds()
    $sx=$width/$bounds.Width
    $sy=$height/$bounds.Height
    $matrix=[Drawing.Drawing2D.Matrix]::new($sx,0,0,$sy,$left-$bounds.X*$sx,$top-$bounds.Y*$sy)
    $path.Transform($matrix)
    $edge=[Drawing.Pen]::new($brush,[single]($height*.036))
    $edge.LineJoin=[Drawing.Drawing2D.LineJoin]::Round
    $g.DrawPath($edge,$path)
    $g.FillPath($brush,$path)
    $edge.Dispose()
    $family.Dispose()
    $matrix.Dispose()
    $path.Dispose()
}
Add-SignLine 'P' $red 218 201 235 319
Add-SignLine '300円' $red 664 203 815 323
Add-SignLine '〈当日最大料金〉' $ink 808 586 672 73
Add-SignLine '60分／100円' $ink 39 751 686 123
Add-SignLine '終日共通' $ink 45 902 279 48
Add-SignLine '〈石川町パーキング〉' $white 891 1008 602 65
Add-SignLine '領収書を発行いたします' $white 38 1105 743 63
$image.Save("$PSScriptRoot/../Assets/Resources/Local/Parking.png",[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$image.Dispose()
$pen.Dispose()
foreach($brush in $ink,$red,$white,$blue){$brush.Dispose()}

$image=[Drawing.Bitmap]::new(2048,384)
$g=[Drawing.Graphics]::FromImage($image)
$g.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([Drawing.ColorTranslator]::FromHtml('#27473e'))
$ivory=New-SignBrush '#fff4cc'
$pen=[Drawing.Pen]::new($ivory,5)
$g.DrawRectangle($pen,20,20,2008,344)
Add-SignLine '港の見える丘公園' $ivory 142 62 1764 165
Add-SignLine 'H A R B O R   V I E W   P A R K' $ivory 379 266 1290 51
$image.Save("$PSScriptRoot/../Assets/Resources/Local/HarbourPark.png",[Drawing.Imaging.ImageFormat]::Png)
$ivory.Dispose()
$pen.Dispose()
$g.Dispose()
$image.Dispose()
