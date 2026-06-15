using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.AddChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovatorBase.Locators.Grid.RelationshipGrid;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;

using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;



namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class ECOAffectedItemHandling : SingleTestBase
    {
       // private const string itemTypeName = "Express ECO";
       // private const string ECONumberProperty = "item_number";
        private string ECOColumnName, RelationshipTabName;
        private ECO ecodata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\ECO\Resources\ecodata.json");
            string jsonContent = File.ReadAllText(jsonPath);

            ecodata = Newtonsoft.Json.JsonConvert.DeserializeObject<ECO>(jsonContent);
            ECOColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Express ECO", "item_number"));
            RelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Express ECO Impact Matrix"));

        }

        [Test, Order(2)]
        public void ECOAffectedItemHandlingTest()
        {
            var DocumentNumber = ecodata.DocumentNumber;

            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Change Management -> Express ECO
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Change Management/Express ECO").BySecondaryMenu);

            // 3.Search for 'ECO', open it
            // Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ECOColumnName, CreateECO.GeneratedECONumber } }));
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ECOColumnName, "ECO-00008822" } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

           // 5.Go to 'Impact Matrix' tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
            Actor.AttemptsTo(Select.RelationshipTab.WithName(RelationshipTabName).InRelationshipsPanel(relationshipsPanel));
            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
          
          AddItemToImpactMatrixRelationshipChain addItemChain = new AddItemToImpactMatrixRelationshipChain();
            Actor.AttemptsTo(addItemChain.ByAddItemButton);
           
            // Get dialog container
            var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);

            // Search document explicitly in dialog
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { "Item Number", DocumentNumber } }));

            var rowNumber = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, DocumentNumber, "Item Number"));

            // Select item in Search Dialog:
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(rowNumber));

            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            // Save parent item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Click on edit button 
            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);
            var editButton = ItemCommandBarElements.EditButtonOf(commandBar);
            Actor.AttemptsTo(Click.On(editButton));

           // Assertion of attcahed document in relationship grid
            Actor.ChecksThat(RelationshipGridState.Unfrozen.HasItemWithValueInColumn(relationship, DocumentNumber, "Item Number"), Is.True);
           
            // Save parent item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);
        }
    }
}


