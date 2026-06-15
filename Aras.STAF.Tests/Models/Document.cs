namespace Aras.STAF.Tests.Models
{  
    public class Document
    {
        public string DocumentNumber { get; set; }
        public string DocumentName { get; set; }
        public string Description { get; set; }
        public string classification { get; set; }

        public string filepath { get; set; }
        public string ToState { get; set; }

    }
}