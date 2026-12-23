// Prints a city's plan as the island maker lays it, every float by its bits, so two runtimes' plans can be compared line for line (B382).
using System; using System.IO; using System.Linq; using UnityEngine;
public static class Dump {
 static string B(float f)=>BitConverter.ToInt32(BitConverter.GetBytes(f),0).ToString("x8");
 public static void Main2(string[] a){
  int seed=int.Parse(a[0]); string theme=a[1];
  using var o=new StreamWriter(a[2]);
  var placed=IslandLayout.All(seed,IslandWorld.Current.HandMade(seed));
  var ws=WorldSites.Make(seed,placed);
  o.WriteLine("placed "+placed.Count);
  int key=ws.cityKeys.First(k=>ws.ThemeOf(k).id==theme);
  var p=placed.First(x=>x.key==key);
  foreach(var f in typeof(IslandRecipe).GetFields()) if(f.FieldType==typeof(float)&&!f.IsStatic) o.WriteLine("recipe "+f.Name+" "+B((float)f.GetValue(p.recipe)));
  o.WriteLine("seed "+p.recipe.seed);
  var shape=IslandMaker.Fitted(p.recipe,out _);
  for(int i=-10;i<=10;i++)for(int j=-10;j<=10;j++) o.WriteLine($"ground {i} {j} "+B(shape.Height(new Vector2(i*37.3f,j*41.7f))));
  var sites=IslandMaker.Settle(shape,SiteGrant.City,ws.OrderOf(p));
  var c=sites.city;
  o.WriteLine("city "+c.name+" "+B(c.quay.x)+" "+B(c.quay.y)+" "+B(c.market.x)+" "+B(c.market.y)+" radius "+B(c.radius));
  foreach(var x in c.areas) o.WriteLine("area "+x.kind+" "+x.name+" "+B(x.at.x)+" "+B(x.at.y)+" "+B(x.radius));
  foreach(var x in c.streets) o.WriteLine("street "+x.kind+" "+x.name+" "+x.way.points.Count+" "+B(x.Length)+" "+B(x.way.points[0].x)+" "+B(x.way.points[0].y));
  o.WriteLine("plots "+c.plots.Count);
 }}

namespace System.Runtime.CompilerServices{[System.AttributeUsage(System.AttributeTargets.Method)]public class ModuleInitializerAttribute:System.Attribute{} public static class IsExternalInit{}}
