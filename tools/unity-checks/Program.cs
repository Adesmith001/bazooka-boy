using BlastPuzzle;
using System.Numerics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

static void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
var rectangle=new List<Vector2>{new(-1,-.8f),new(1,-.8f),new(1,.8f),new(-1,.8f)};
var cutter=BlastGeometry.Circle(Vector2.Zero,.58f);
var parts=BlastGeometry.Subtract(rectangle,cutter);
float remaining=parts.Sum(BlastGeometry.Area);
Check(Math.Abs(remaining-(3.2f-BlastGeometry.Area(cutter)))<0.001f,"Centered crater area must equal actual polygon subtraction");
Check(parts.All(p=>p.Count>=3 && BlastGeometry.Area(p)>0),"No degenerate output polygons");
var repeated=parts.SelectMany(p=>BlastGeometry.Subtract(p,cutter)).ToList();
Check(Math.Abs(repeated.Sum(BlastGeometry.Area)-remaining)<0.001f,"Repeating the same cut must not refill or repeatedly erode the crater");
Check(BlastGeometry.Components(parts).Count==1,"Ring around enclosed crater stays connected");
var slab=new List<Vector2>{new(-1.2f,-.2f),new(1.2f,-.2f),new(1.2f,.2f),new(-1.2f,.2f)};
Check(BlastGeometry.Components(BlastGeometry.Subtract(slab,cutter)).Count==2,"Cut slab must split into two components");
var outside=BlastGeometry.Subtract(rectangle,BlastGeometry.Circle(new(4,4),.58f));
Check(Math.Abs(outside.Sum(BlastGeometry.Area)-3.2f)<0.001f,"A distant blast cannot change terrain area");
var covered=BlastGeometry.Subtract(rectangle,BlastGeometry.Circle(Vector2.Zero,4));
Check(covered.Count==0,"A covering blast must remove all geometry");
Console.WriteLine("PASS: Unity C# polygon subtraction, enclosed craters, connectivity, split slabs and distant/covering blasts");
var project=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../UnityGame"));
foreach(string file in Directory.GetFiles(Path.Combine(project,"Assets"),"*.cs",SearchOption.AllDirectories))
{
    var diagnostics=CSharpSyntaxTree.ParseText(File.ReadAllText(file),new CSharpParseOptions(LanguageVersion.CSharp9).WithPreprocessorSymbols("UNITY_EDITOR")).GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();
    Check(diagnostics.Length==0,file+": "+string.Join("; ",diagnostics.Select(d=>d.ToString())));
}
Console.WriteLine("PASS: all Unity C# files parse as C# 9 (Unity API compilation still requires the editor)");
using(var campaign=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(project,"Assets/Resources/campaign.json"))))
{
    var root=campaign.RootElement;
    Check(root.GetProperty("targetLevels").GetInt32()==500,"Campaign target must exceed 400 levels");
    Check(root.GetProperty("chapterCount").GetInt32()*root.GetProperty("levelsPerChapter").GetInt32()==500,"Chapter totals must match the campaign target");
    Check(root.GetProperty("offline").GetBoolean()&&!root.GetProperty("advertisements").GetBoolean()&&!root.GetProperty("paidContent").GetBoolean(),"Campaign stays offline, ad-free and free to play");
}
Console.WriteLine("PASS: 500-level campaign target, chapter totals and free/offline content settings");
