using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

// Needed for Search Dialog
using Aras.TAF.ArasInnovatorBase.Locators.Dialogs.SearchDialog;
using Aras.TAF.Core;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(5)]
    public class CreateBOM : SingleTestBase
    {
        private string partNumberColumnName, DocRelationshipTabName;
        private PartInfo partInfo;
      

         protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\Part\Resources\partinfo.json");
            string jsonContent = File.ReadAllText(jsonPath);
            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));
            DocRelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Part BOM"));

        }       

        [Test, Order(5)]
        public void CreateBOMTest()
        {

            string partNumber = partInfo.PartNumber;
            string PartBom1 = partInfo.PartBOM1;
            string PartBom2 = partInfo.PartBOM2;

            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));


            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5.Go to 'BOM' tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
            Actor.AttemptsTo(Select.RelationshipTab.WithName(DocRelationshipTabName).InRelationshipsPanel(relationshipsPanel));

            //to click on add parts button
            var selcetItemButtom = Actor.AsksFor(RelationshipCommandBarContent.SelectItemsButton);
            Actor.AttemptsTo(Click.On(selcetItemButtom));

            //get dialog container
            var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);

            // Set searching criteria in the opened dialog and run search:
            
            Actor.AttemptsTo(Wait.UntilTargetIsPresent(dialogContainer));
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { partNumberColumnName, PartBom1 } }));

            // Find specific value in the Search Dialog property and click OK button:
            var row1 = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, PartBom1 , partNumberColumnName));            

            // Select item in Search Dialog:
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(row1));
            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            //to click on add parts button
            _ = Actor.AsksFor(RelationshipCommandBarContent.SelectItemsButton);
            Actor.AttemptsTo(Click.On(selcetItemButtom));

            //get dialog container
            _ = Actor.AsksFor(ItemPageContent.DialogsContainer);
            // clicking on clear button
            _ = Actor.AttemptsTo( Click.On(SearchDialogElements.ClearSearchButtonIn(dialogContainer)));

            // Set searching criteria in the opened dialog and run search:
           
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { partNumberColumnName, PartBom2 } }));
            var row2 = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, PartBom2 , partNumberColumnName));
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(row2));
            
            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            //  Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

        }

    }
}


