namespace Aras.STAF.Tests.Models
{
    public class TestInfo
    {
        public PartData1 Part { get; set; }

        public DocumentData Document { get; set; }

        public ECOData ECO { get; set; }

        
    }

    public class PartData1
    {
        public string PartNumber { get; set; }
        public string PartName { get; set; }

        public string DocumentNumber { get; set; }

        public string PartBOM1 { get; set; }

        public string PartBOM2 { get; set; }

        public string ECOTitle { get; set; }
    }

    public class DocumentData
    {
        public string DocumentNumber { get; set; }
        public string DocumentName { get; set; }
        public string Description { get; set; }
        public string classification { get; set; }

        public string filepath { get; set; }
        public string ToState { get; set; }
    }

    public class ECOData
    {
        public string ECOTitle { get; set; }

        public string ECONumber { get; set; }

        public string DocumentNumber { get; set; }
        public string PartNumber { get; set; }
        public string CADDocumentNumber { get; set; }

        public string AssignmentIdentity { get; set; }

    }

   
}