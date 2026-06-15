using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using DocumentFormat.OpenXml.Wordprocessing;
using NUnit.Framework;
using System.IO;
using Aras.STAF.Tests.Models;
using Aras.TAF.Core.NUnit.Extensions;
using System;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreatePart : SingleTestBase
    {
        private const string TestDataFolder = @"DataContainer\TestSamples\Part";
        private const string itemTypeName = "Part";
        private const string itemNumberProperty = "item_number";
        private const string nameProperty = "name";
        private const string duedateproperty = "_due_date";

        private PartInfo partInfo;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Part\Resources\partinfo.json");

            string jsonContent = File.ReadAllText(jsonPath);

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
           
        }

        [Test, Order(1)]
        public void CreatePartTest()
        {
            string partNumber = partInfo.PartNumber;
            string partName = partInfo.PartName;
            string duedate = partInfo.DueDate;
            
            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Part search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(partNumber).ForProperty(itemNumberProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(partName).ForProperty(nameProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(duedate).ForProperty(duedateproperty).OnForm(form));
            
            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(),Close.ActiveItemPage.ByCloseButton);

            // 6. Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, itemNumberProperty));
            
            // 7. Open created part
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, partNumber).ByDoubleClick);
        }
    }
}
