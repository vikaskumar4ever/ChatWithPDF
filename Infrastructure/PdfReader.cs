using ChatWithPDF.Application;
using UglyToad.PdfPig;
namespace ChatWithPDF.Infrastructure;
public class PdfReader:IPdfReader { public IEnumerable<(int Page,string Text)> Read(Stream stream) { using var doc=PdfDocument.Open(stream); foreach(var page in doc.GetPages()) yield return (page.Number,page.Text); } }
