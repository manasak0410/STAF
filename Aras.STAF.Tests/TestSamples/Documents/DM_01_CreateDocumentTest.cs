using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.UiActions.TreeActions;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Locators.Dialogs.ClassificationDialogs;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreateNewDocument : SingleTestBase
    {
        private const string itemTypeName = "Document";
        private const string itemNumberProperty = "item_number";
        private const string nameProperty = "name";
        private const string descriptionProperty = "description";
        private Document documentdata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Document\Resources\documentdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            documentdata = Newtonsoft.Json.JsonConvert.DeserializeObject<Document>(jsonContent);

        }

        [Test, Order(1)]
        public void CreateNewDocumentTest()
        {
            // 🔹 Use unique Document number

            string docNumber = documentdata.DocumentNumber;
            string docName = documentdata.DocumentName;
            string description = documentdata.Description;
            

            //  Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            //  Open Document search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Document").BySecondaryMenu);

            //  Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);

            //  Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            // click on classification
            Actor.AttemptsTo(Open.Dialog.Classification.ForPropertyOnItemForm("classification").ByButton);

            var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
            var treeContainer = ClassificationDialogElements.TreeContainer(dialogContainer);

            // Set classification 
            Actor.AttemptsTo(new CommonSelectNodeOfTree(new[] { documentdata.classification }, treeContainer));
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            //fill the form
            Actor.AttemptsTo(Set.NewValue(docNumber).ForProperty(itemNumberProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(docName).ForProperty(nameProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));

            //  Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            //  Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, itemNumberProperty));

            //  Open created Document
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, docNumber).ByDoubleClick);
        }
    }
}