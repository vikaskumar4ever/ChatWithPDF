using ChatWithPDF.Domain;
namespace ChatWithPDF.Application;
public interface IPdfReader { IEnumerable<(int Page,string Text)> Read(Stream stream); }
public interface IAi { Task<float[]> Embed(string text,CancellationToken ct); Task<string> Answer(string question,string context,CancellationToken ct); }
public interface IIndex { Task Save(Chunk chunk,CancellationToken ct); Task<IReadOnlyList<Chunk>> Search(string documentId,float[] vector,CancellationToken ct); }
public record AnswerResult(string Answer, int[] Pages);
public class Rag(IPdfReader pdf,IAi ai,IIndex index) {
 public static IEnumerable<string> Split(string text,int size=1200,int overlap=150) {
 if(size<=0 || overlap<0 || overlap>=size) throw new ArgumentException("Invalid chunk settings");
 for(int i=0;i<text.Length;i+=size-overlap) { yield return text.Substring(i,Math.Min(size,text.Length-i)); if(i+size>=text.Length) break; }
 }
 public async Task<string> Upload(Stream stream,CancellationToken ct) {
 var id=Guid.NewGuid().ToString("N"); int count=0;
 foreach(var page in pdf.Read(stream)) foreach(var text in Split(page.Text)) { if(string.IsNullOrWhiteSpace(text)) continue; await index.Save(new Chunk(Guid.NewGuid().ToString("N"),id,page.Page,text,await ai.Embed(text,ct)),ct); count++; }
 if(count==0) throw new ArgumentException("PDF has no extractable text"); return id;
 }
 public async Task<AnswerResult> Ask(string id,string question,CancellationToken ct) {
 var hits=await index.Search(id,await ai.Embed(question,ct),ct);
 if(hits.Count==0) return new("No relevant document content found.",[]);
 return new(await ai.Answer(question,string.Join("\n",hits.Select(x=>$"Page {x.Page}: {x.Text}")),ct),hits.Select(x=>x.Page).Distinct().ToArray());
 }
}
