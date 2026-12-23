// Compiles the core's files into lib.dll for netstandard2.1: "plain" as written, "game" with every float sum outside core/UnityMath rounded to single, "all" with every float sum rounded (B382).
using System; using System.IO; using System.Linq; using System.Collections.Generic;
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax; using Microsoft.CodeAnalysis.Emit;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
class RW:CSharpSyntaxRewriter{
 public SemanticModel m; public static int n;
 bool F(ExpressionSyntax e){var t=m.GetTypeInfo(e); return t.Type?.SpecialType==SpecialType.System_Single && !m.GetConstantValue(e).HasValue;}
 static ExpressionSyntax C(ExpressionSyntax e){n++;return ParenthesizedExpression(CastExpression(PredefinedType(Token(SyntaxKind.FloatKeyword)),ParenthesizedExpression(e.WithoutTrivia()))).WithTriviaFrom(e);}
 public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax e){bool f=F(e)&&e.Kind() is SyntaxKind.AddExpression or SyntaxKind.SubtractExpression or SyntaxKind.MultiplyExpression or SyntaxKind.DivideExpression or SyntaxKind.ModuloExpression; f=f&&F(e); var r=(ExpressionSyntax)base.VisitBinaryExpression(e); return f?C(r):r;}
 public override SyntaxNode VisitAssignmentExpression(AssignmentExpressionSyntax e){
  var k=e.Kind() switch{SyntaxKind.AddAssignmentExpression=>SyntaxKind.AddExpression,SyntaxKind.SubtractAssignmentExpression=>SyntaxKind.SubtractExpression,SyntaxKind.MultiplyAssignmentExpression=>SyntaxKind.MultiplyExpression,SyntaxKind.DivideAssignmentExpression=>SyntaxKind.DivideExpression,_=>SyntaxKind.None};
  bool f=k!=SyntaxKind.None&&e.Left is IdentifierNameSyntax&&m.GetTypeInfo(e.Left).Type?.SpecialType==SpecialType.System_Single;
  var r=(AssignmentExpressionSyntax)base.VisitAssignmentExpression(e); if(!f)return r;
  return AssignmentExpression(SyntaxKind.SimpleAssignmentExpression,r.Left,C(BinaryExpression(k,r.Left.WithoutTrivia(),ParenthesizedExpression(r.Right)))).WithTriviaFrom(e);}
}
class P{static void Main(string[] a){
 var files=File.ReadAllLines(a[0]); bool engine=a[2]=="all", plain=a[2]=="plain"; var po=new CSharpParseOptions(LanguageVersion.CSharp9);
 var trees=files.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),po,f,System.Text.Encoding.UTF8)).ToList();
 var rs=Directory.GetFiles(a[3],"*.dll").Select(f=>MetadataReference.CreateFromFile(f));
 var c=CSharpCompilation.Create("lib",trees,rs,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,optimizationLevel:OptimizationLevel.Release));
 var o=trees.Select(t=>plain||(!engine&&t.FilePath.Contains("/UnityMath/"))?t:CSharpSyntaxTree.Create((CSharpSyntaxNode)new RW{m=c.GetSemanticModel(t)}.Visit(t.GetRoot()),po,t.FilePath,System.Text.Encoding.UTF8)).ToList();
 Console.WriteLine(RW.n+" casts"); var d=CSharpCompilation.Create("lib",o,rs,c.Options); using var s=File.Create(a[1]); var r=d.Emit(s); foreach(var x in r.Diagnostics.Where(x=>x.Severity==DiagnosticSeverity.Error).Take(8))Console.WriteLine(x);}}
