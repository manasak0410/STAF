using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;
using Close = Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains.Close;


namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class AMREdit : SingleTestBase
    {
        private const string itemTypeName = "d_amr";
        private const string AMRNumberProperty = "item_number";
        private const string DFPProjectProperty = "_dfp_project";
        private const string descriptionProperty = "_description";
        private AMR AMRData;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\amr\Resources\amrdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            AMRData = Newtonsoft.Json.JsonConvert.DeserializeObject<AMR>(jsonContent);

        }


        [Test, Order(2)]
        public void AMREditTest()
        {
            // 🔹 Use unique AMR number
            string AMRNumber = CreateAMR.GeneratedAMRNumber;
            string description = "description edited";
            string AMRNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, AMRNumberProperty));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open AMR search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_amr").BySecondaryMenu);

            // 3.Search for 'AMR', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { AMRNumberColumnName, AMRNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));            

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton );

            // Search for AMR in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { AMRNumberColumnName, AMRNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, BaseWait.UntilDocumentIsLoaded);

            // Assertion of changes     
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(descriptionProperty), Is.EqualTo(description.ToUpper()));

        }
    }
}