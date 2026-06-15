using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;
using Close = Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains.Close;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class PartEdit : SingleTestBase
    {
        private string partNumberColumnName;
        private PartInfo partInfo;
        private const string TestDataFolder = @"DataContainer\TestSamples\Part";
        private const string itemNumberProperty = "item_number";
        private const string nameProperty = "name";
        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Part\Resources\partinfo.json");

            string jsonContent = File.ReadAllText(jsonPath);

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);

        }

        [Test, Order(2)]
        public void PartEditTest()
        {
            // 🔹 Use unique part number
            string partNumber = partInfo.PartNumber;
            string partName = "Part Name edited";

            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Part search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").BySecondaryMenu);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));            

            // 4.Click 'Edit' button
           Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(partName).ForProperty(nameProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(true).ForCheckboxProperty("_ida_published_successfully").OnForm(form));
            
            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // Search for part in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, BaseWait.UntilDocumentIsLoaded);

            // Assertion of changes
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(nameProperty), Is.EqualTo(partName.ToUpper()));

        }
    }
}