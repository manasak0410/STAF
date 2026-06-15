using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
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
    public class CreateAMR : SingleTestBase
    {
        private const string itemTypeName = "d_amr";
        private const string AMRNumberProperty = "item_number";
        private const string DFPProjectProperty = "_dfp_project";
        private const string descriptionProperty = "_description";
        public static string GeneratedAMRNumber;

        private AMR AMRData;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\amr\Resources\amrdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            AMRData = Newtonsoft.Json.JsonConvert.DeserializeObject<AMR>(jsonContent);
        }

        [Test, Order(1)]
        public void CreateAMRTest()
        {
            string DFPProject = AMRData.DFPProject;
            string description = AMRData.Description;


            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open AMR search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_amr").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(DFPProject).ForProperty(DFPProjectProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));

            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // 6. Getting and saving System Generated AMR Number
            var AMRNumber = Actor.AsksFor(ItemPageState.FieldValue(AMRNumberProperty)).ToString();
            Console.WriteLine($"Generated ECO Number: {AMRNumber}");
            GeneratedAMRNumber = AMRNumber;

            // 7. Close current Item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // 8. Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, AMRNumberProperty));

            // 9. Open created AMR
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, AMRNumber).ByDoubleClick);

        }
    }
}
