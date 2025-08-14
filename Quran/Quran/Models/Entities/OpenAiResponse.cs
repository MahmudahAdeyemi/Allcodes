namespace Quran.Models.Entities
{
    public class OpenAiResponse
    {
        public string Id { get; set; }
        public List<OpenAiOutput> Output { get; set; }

    }
    public class OpenAiOutput
    {
        public string Id {  set; get; }
        public List<OpenAiContent> Content { set; get; }
    }
    public class OpenAiContent
    {
        public string Text { set; get; }
    }
}
