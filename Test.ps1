param([Parameter(Mandatory)][string]$GameDir)
$g=$GameDir
Set-Location $PSScriptRoot
$ErrorActionPreference='Stop'
$dll=(Resolve-Path bin/Release/net6.0/InfAuto.dll).Path
Add-Type -Path "$g\MelonLoader\net6\Mono.Cecil.dll"
$game=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$g\MelonLoader\Il2CppAssemblies\Il2CppGame.dll").MainModule
$m=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($dll).MainModule
if($m.AssemblyReferences.Name -contains 'AutoPlayPanel' -or $m.ModuleReferences.Count){throw 'unexpected dependency'}
$hooks=Get-Content Source/Interop/Hooks.cs -Raw
$matchesAll=[regex]::Matches($hooks,'Bind<\w+>\("([^"]+)", "([^"]+)"')
if($matchesAll.Count -ne 8){throw 'missing hooks'}
foreach($match in $matchesAll){
 $type=$game.Types | Where-Object Name -ceq $match.Groups[1].Value
 $method=@($type.Methods | Where-Object Name -ceq $match.Groups[2].Value)
 if($method.Count -ne 1 -or !$method[0].IsPublic){throw $match.Value}
}
"8 hooks PASS"
$asm=[Reflection.Assembly]::LoadFile($dll)
$flags=[Reflection.BindingFlags]'Instance,NonPublic,Public'
function New-Instance([string]$name,[object[]]$values){[Activator]::CreateInstance($asm.GetType("InfAuto.$name"),$flags,$null,$values,$null)}
$chart=New-Instance Chart @()
$noteType=$asm.GetType('InfAuto.ChartNote')
$notes=[Array]::CreateInstance($noteType,2)
$notes[0]=New-Instance ChartNote @(100,100,0,0,1,1,[float]0,[float]0,[float]0,[float]0,0,1L)
$notes[1]=New-Instance ChartNote @(100,400,1,1,1,1,[float]0,[float]0,[float]0,[float]0,0,2L)
$chart.GetType().GetField('Notes',$flags).SetValue($chart,$notes)
$floor=New-Instance Floor @($chart,$null)
$tick=$floor.GetType().GetMethod('Tick',$flags)
$ptr=[Runtime.InteropServices.Marshal]::AllocHGlobal(144)
try{
 foreach($step in @(@(91,0,0,0),@(92,1,1,1),@(100,0,1,1),@(150,0,0,1),@(439,0,0,1),@(440,0,0,0))){
 $tick.Invoke($floor,@($ptr,[double]($step[0]/1000),[double]$step[0]))
 $j=1
 foreach($offset in 0,1,25){if([Runtime.InteropServices.Marshal]::ReadByte($ptr,$offset) -ne $step[$j++]){throw "bad input $step"}}
 }
 "6 timing tests PASS"
}finally{[Runtime.InteropServices.Marshal]::FreeHGlobal($ptr)}
$geometry=$asm.GetType("InfAuto.BarGeometry")
$center=$geometry.GetMethods([Reflection.BindingFlags]'Static,NonPublic') | Where-Object {$_.Name -eq 'CurrentCentreX' -and $_.GetParameters().Length -eq 2}
$sky=New-Instance ChartNote @(100,300,0,0,5,4,[float]0,[float]1,[float]0.2,[float]0.2,0,3L)
foreach($time in 50,100,200,300,350){
 $v=$center.Invoke($null,@($sky,[double]$time))
 if([Math]::Abs($v-[Math]::Clamp(($time-100)/200.0,0.0,1.0)) -gt 0.0001){ throw "sky $time" }
}
"5 sky tests PASS"
$fields=Get-Content Source/Interop/Offsets.cs -Raw
$n=0
foreach($pair in [regex]::Matches($fields,'"([^"]+)", "([^"]+)"')){
 $type=$game.Types | Where-Object Name -ceq $pair.Groups[1].Value
 if($type.Properties.Name -cnotcontains $pair.Groups[2].Value -and $type.Fields.Name -cnotcontains ("NativeFieldInfoPtr_"+$pair.Groups[2].Value)){throw $pair.Value}
 $n++
}
"$n field references PASS"
