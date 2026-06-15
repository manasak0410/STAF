using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreateECO : SingleTestBase
    {
        private const string itemTypeName = "Express ECO";
        private const string ECONumberProperty = "item_number";
        private const string titleProperty = "title";
        private const string changeReasonProperty = "d_reason_for_change";
        private const string NonMetallicProperty = "_non_metallic";
        public static string GeneratedECONumber;


        private ECO ecodata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\ECO\Resources\ecodata.json");
            string jsonContent = File.ReadAllText(jsonPath);

            ecodata = Newtonsoft.Json.JsonConvert.DeserializeObject<ECO>(jsonContent);
        }

            [Test, Order(1)]
        public void CreateECOTest()
        {
            // 🔹 Use unique ECO number

            string ECOTitle = ecodata.ECOTitle;
            string changeReason = "VENDOR ERROR";
            string nonmetallicdropdown = "No";

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Change Management -> Express ECO search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Change Management/Express ECO").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(),Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(Set.NewValue(ECOTitle).ForProperty(titleProperty).OnForm(form));           
            Actor.AttemptsTo(Set.NewValue(changeReason).ForProperty(changeReasonProperty).OnForm(form));
            Actor.AttemptsTo(TAF.ArasInnovator.Actions.Chains.SelectChains.Select.Option(nonmetallicdropdown).ForDropdownProperty(NonMetallicProperty).OnForm(form));

            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            var ecoNumber = Actor.AsksFor(ItemPageState.FieldValue(ECONumberProperty)).ToString();
            GeneratedECONumber = ecoNumber;

            Console.WriteLine($"Generated ECO Number: {ecoNumber}");

            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // 6. Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, ECONumberProperty));

            // 7. Open created ECO
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, ecoNumber).ByDoubleClick);
        }
    }
}