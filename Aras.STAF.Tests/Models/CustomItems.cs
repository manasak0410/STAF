namespace Aras.STAF.Tests.Models
{


    public class CustomItems
    {
        public TestData TestData { get; set; }
    }



        public class TestData

    {
        public string itemTypeName { get; set; }
        public string ParentPartNumber { get; set; }
        public string PartNumberToUpgradeSequence { get; set; }
        public string ChildPartNumber { get; set; }
        public string CADNumber { get; set; }
        public string filepath { get; set; }


    }
}