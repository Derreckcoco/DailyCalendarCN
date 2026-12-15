$f="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /target:winexe /codepage:65001 /out:日历待办.exe /lib:"$f\WPF" /r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll Calendar.cs
if($LASTEXITCODE){throw "Calendar build failed"}
& "$f\csc.exe" /nologo /target:winexe /codepage:65001 /out:日历待办安装.exe /resource:日历待办.exe,calendar Setup.cs
if($LASTEXITCODE){throw "Installer build failed"}
Compress-Archive -LiteralPath .\日历待办.exe -DestinationPath 日历待办免安装.zip -Force
