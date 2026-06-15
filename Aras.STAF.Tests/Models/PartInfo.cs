namespace Aras.STAF.Tests.Models
{
    public class PartInfo
    {
        public string PartNumber { get; set; }
        public string PartName { get; set; }

        public string DocumentNumber { get; set; }

        public string PartBOM1 { get; set; }

        public string PartBOM2 { get; set; }

        public string ECOTitle { get; set; }
        public string DueDate { get; set; }
        public string ToState { get; set; }
    }
}