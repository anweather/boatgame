#!/bin/bash
set -e
here=$(cd "$(dirname "$0")" && pwd); root=$(cd "$here/../../../../.." && pwd); work=$1; seed=$2; kind=$3
[ -n "$kind" ] || { echo "run.sh <work folder> <seed> <city kind>"; exit 2; }
mkdir -p "$work/rw" "$work/net" "$work/out"; work=$(cd "$work" && pwd); cd "$work"
ref=$(dirname "$(readlink -f "$(command -v dotnet)")")/packs/NETStandard.Library.Ref/2.1.0/ref/netstandard2.1
cp "$here/Rounded.cs" rw/
echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup><ItemGroup><PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.8.0"/></ItemGroup></Project>' > rw/rw.csproj
dotnet build rw -c Release -v q -nologo
dotnet msbuild "$root/core/World/World.csproj" -getItem:Compile | grep '"FullPath"' | cut -d'"' -f4 | grep -v -e /obj/ -e /ValleyChem/ -e /core/World/ > files.txt
echo "$here/Dump.cs" >> files.txt
echo 'class P { static void Main(string[] a) { Dump.Main2(a); } }' > H.cs
for v in plain game all; do
  mkdir -p $v; dotnet rw/bin/Release/net8.0/rw.dll files.txt $v/lib.dll $v "$ref"
  mcs -r:$v/lib.dll -r:/usr/lib/mono/4.5/Facades/netstandard.dll H.cs -out:$v/h.exe
done
cp H.cs net/
echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup><ItemGroup><Reference Include="../plain/lib.dll"/></ItemGroup></Project>' > net/net.csproj
dotnet build net -c Release -v q -nologo
o=out/$seed
dotnet net/bin/Release/net8.0/net.dll $seed $kind $o-net.txt & a=$!
mono -O=float32 plain/h.exe $seed $kind $o-mono-single.txt & b=$!
mono -O=-float32 plain/h.exe $seed $kind $o-mono-double.txt & c=$!
mono -O=-float32 all/h.exe $seed $kind $o-mono-double-all-rounded.txt & d=$!
wait $a; wait $b; wait $c; wait $d
for m in mono-single mono-double mono-double-all-rounded; do
  if cmp -s $o-net.txt $o-$m.txt; then echo "$m: the same as .NET"; else echo "$m: $(diff $o-net.txt $o-$m.txt | grep -c '^>') lines differ from .NET's"; fi
done
