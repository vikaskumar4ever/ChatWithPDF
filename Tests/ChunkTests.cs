using Xunit; using ChatWithPDF.Application;
public class ChunkTests { [Fact] public void ShortText()=>Assert.Equal(new[]{"abc"},Rag.Split("abc")); [Fact] public void Overlap()=>Assert.Equal(new[]{"abcd","defg","gh"},Rag.Split("abcdefgh",4,1)); [Fact] public void Invalid()=>Assert.Throws<ArgumentException>(()=>Rag.Split("abc",2,2).ToArray()); }
