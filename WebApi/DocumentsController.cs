using ChatWithPDF.Application;
using Microsoft.AspNetCore.Mvc;
namespace ChatWithPDF.WebApi;
[ApiController,Route("api/documents")]
public class DocumentsController(Rag rag):ControllerBase {
 [HttpPost,RequestSizeLimit(10_485_760)] public async Task<IActionResult> Upload(IFormFile file,CancellationToken ct) { if(file.Length==0 || !file.FileName.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)) return BadRequest("PDF required"); using var stream=file.OpenReadStream(); try { return Ok(new {documentId=await rag.Upload(stream,ct)}); } catch(ArgumentException e){return BadRequest(e.Message);} }
 [HttpPost("{id}/ask")] public async Task<IActionResult> Ask(string id,Question request,CancellationToken ct) { if(!Guid.TryParseExact(id,"N",out _) || string.IsNullOrWhiteSpace(request.Text)) return BadRequest(); return Ok(await rag.Ask(id,request.Text,ct)); }
 public record Question(string Text);
}
