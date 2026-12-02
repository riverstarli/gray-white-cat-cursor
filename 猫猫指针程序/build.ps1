$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$csc=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
$res=Get-ChildItem assets -File | ForEach-Object { '/resource:'+$_.FullName+','+$_.Name }
& $csc /nologo /target:winexe /platform:anycpu /win32icon:assets/cat.ico /optimize+ /r:System.Xml.Linq.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll '/out:../猫猫Windows指针.exe' @res CatCursor.cs
if($LASTEXITCODE){throw '编译失败'}
