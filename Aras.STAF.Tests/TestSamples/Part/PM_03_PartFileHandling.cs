using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovator.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.EditChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using static Aras.TAF.ArasInnovator12.Domain.Locale.Innovator.LocaleKeys.Innovator.ContextMenu;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(3)]
    public class PartFileHAndling : SingleTestBase
    {
        private PartInfo partInfo;
        private string partNumberColumnName, DocRelationshipTabName, DocNumberColumnName;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
               TestContext.CurrentContext.TestDirectory,
               @"DataContainer\TestSamples\Part\Resources\partinfo.json");
            string jsonContent = File.ReadAllText(jsonPath);

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));
            DocRelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Part Document"));
            DocNumberColumnName = "Document Number";
        }

        [Test, Order(3)]
        public void PartFileHAndlingTest()
        {
            string partNumber = partInfo.PartNumber;
            String DocumentNumber = partInfo.DocumentNumber;
            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));
           
            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5.Go to 'Documents' tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);

            Actor.AttemptsTo(Select.RelationshipTab.WithName(DocRelationshipTabName).InRelationshipsPanel(relationshipsPanel));
            //to click on add documents button
            var selcetItemButtom = Actor.AsksFor(RelationshipCommandBarContent.SelectItemsButton);
            Actor.AttemptsTo(Click.On(selcetItemButtom));

            // Get dialog container
            var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
            Actor.AttemptsTo(Wait.UntilTargetIsPresent(dialogContainer));
            
            // Search document explicitly in dialog
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { DocNumberColumnName, DocumentNumber } }));

            var rowNumber = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, DocumentNumber, DocNumberColumnName));

            // Select item in Search Dialog:
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(rowNumber));

            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            // Save  current Item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Click on edit button 
            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);
            var editButton = ItemCommandBarElements.EditButtonOf(commandBar);
            Actor.AttemptsTo(Click.On(editButton));

            // Assertion of attcahed document in relationship grid
            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.ChecksThat(RelationshipGridState.Unfrozen.HasItemWithValueInColumn(relationship, DocumentNumber, DocNumberColumnName), Is.True);

            // Click Delete button in relationship command bar
            Actor.AttemptsTo(Delete.Item.InRelationshipGrid(relationship).WithRowNumber(1).ByButton);           
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Confirm deletion in the relationship grid
            relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.ChecksThat(RelationshipGridState.Unfrozen.HasItemWithValueInColumn(relationship, DocumentNumber, DocNumberColumnName), Is.False);
            Console.WriteLine("Selected document is deleted from the relationship grid");

            // Save parent item
            Actor.AttemptsTo( Close.ActiveItemPage.ByCloseButton);

        }
    }
}


