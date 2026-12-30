namespace ChatWithPDF.Domain;
public record Chunk(string Id, string DocumentId, int Page, string Text, float[] Vector);
