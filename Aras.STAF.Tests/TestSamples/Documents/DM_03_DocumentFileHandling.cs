using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.DisableChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.UploadChains;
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

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(3)]
    public class DocumentFileHAndling : SingleTestBase
    {
        private Document documentdata;
        private string docNumberLabel, docFilesTabLabel;      

      
        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Document\Resources\documentdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            documentdata = Newtonsoft.Json.JsonConvert.DeserializeObject<Document>(jsonContent);
            docNumberLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "item_number"));
            docFilesTabLabel = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Document File"));

        }

        [Test, Order(3)]
        public void DocumentFileHAndlingTest()
        {
            string docNumber = documentdata.DocumentNumber;
            string attachedFileName = documentdata.filepath.Replace("C:\\Users\\manasak.SG\\Downloads\\","").Trim();

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Go to Design -> Document
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Document").ByLoupeIcon);

            // 3. Search for 'Document', open first result
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { docNumberLabel, docNumber } }));

            // 4. Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5. Navigate to the Files relationship tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
            Actor.AttemptsTo(Select.RelationshipTab.WithName(docFilesTabLabel).InRelationshipsPanel(relationshipsPanel));

            // 6. Wait for the grid to load 
            Actor.AttemptsTo(Wait.UntilDocumentIsLoaded);

            // 6. Disable the native file window so it doesn't hang the browser
            Actor.AttemptsTo(Disable.UploadWindowPopUp);

            // 7. Click the "Add File" button on the Relationship Toolbar
            var addRowButton = Actor.AsksFor(RelationshipCommandBarContent.CreateItemButton);
            Actor.AttemptsTo(Click.On(addRowButton));

            // run Upload action
            Actor.AttemptsTo(Upload.File.ViaInput(documentdata.filepath));
            Console.
                WriteLine("Attache file Name " + attachedFileName);
            // Save  current Item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Click on edit button 
            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);
            var editButton = ItemCommandBarElements.EditButtonOf(commandBar);
            Actor.AttemptsTo(Click.On(editButton));

            // Assertion of attcahed document in relationship grid
            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.ChecksThat(RelationshipGridState.Unfrozen.HasItemWithValueInColumn(relationship, attachedFileName, "Related File [...]"), Is.True);

            // Click Delete button in relationship command bar
            Actor.AttemptsTo(Delete.Item.InRelationshipGrid(relationship).WithRowNumber(1).ByButton);

            // Confirm deletion in the modal dialog
            
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());
            // Confirm deletion in the relationship grid
            relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.ChecksThat(RelationshipGridState.Unfrozen.HasItemWithValueInColumn(relationship, attachedFileName, "Related File [...]"), Is.False);            
            Console.WriteLine("File is deleted from the relationship grid");

            // Save parent item
            Actor.AttemptsTo( Close.ActiveItemPage.ByCloseButton);

        }


    }
}


