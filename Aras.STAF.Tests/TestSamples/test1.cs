using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Models.TocModel;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture]
    public class test1 : SingleTestBase
    {
        private string partNumberColumnName, DocRelationshipTabName, DocNumberColumnName;

        public object RelationshipGridcontent { get; private set; }
        public object RelationshipsGridState { get; private set; }

        protected override void InitActor()
        {
            Actor = new InnovatorActor(new UserInfo
            {
                DatabaseName = "InnovatorSolutions",
                LoginName = "admin",
                Password = "innovator"
            });
        }

        protected override void DisposeActor()
        {
            Actor.Dispose();
        }



        protected override void InitTestData()
        {
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));
            DocRelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Part Document"));
            DocNumberColumnName = "csv doc";
        }


        [Test]
        public void TS_02_RelationshipTest()
        {
            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

            // 3.Search for 'Part001', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, "Part0011" } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5. Navigate to the Files relationship tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
            Actor.AttemptsTo(Select.RelationshipTab.WithName(DocRelationshipTabName).InRelationshipsPanel(relationshipsPanel));
            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);

            // 6. Wait for the grid to load 
            Actor.AttemptsTo(Wait.UntilDocumentIsLoaded);

            //7.gets total number of rows in relationship grid and prints in console

            var rowCount = Actor.AsksFor(RelationshipGridState.RowsCount(relationship));
            Console.Write("no of rows = " + rowCount);

            //8. gets column headers in relationship grid and prints in console
            List<String> colNames = new List<String>();
            colNames = Actor.AsksFor(RelationshipGridState.Unfrozen.ColumnsNames(relationship));
            foreach (var colName in colNames)
            {
                Console.Write("column name = " + colName);
            }

            //9. gets file names in 'Document Number' column and prints in console
            List<String> fileNames = new List<String>();
            fileNames = Actor.AsksFor(RelationshipGridState.Unfrozen.ColumnData(relationship, "Document Number"));

            //10. Deletes the relationship if file name in 'Document Number' column is equal to 'DocNumberColumnName'
            foreach (var fileName in fileNames)
             {
                if (fileName.Equals(DocNumberColumnName))
                {
                    Actor.AttemptsTo(Delete.Item.InRelationshipGrid(relationship).WithValueInColumn(DocNumberColumnName , "Document Number").ByButton);
                    Console.WriteLine("Deleted the relationship with document number = " + DocNumberColumnName);
              }
                    Console.Write("file name in the relationship grid = " + fileName);
             }
            
            //11. Save parent item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

        }
    }
}


