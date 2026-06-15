using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreateDFPProjectTest : SingleTestBase
    {
       
        private DFPProject dfpprojectdata;
        private const string descriptionProperty = "_description";
        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\DFPProject\Resources\dfpprojectdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            dfpprojectdata = Newtonsoft.Json.JsonConvert.DeserializeObject<DFPProject>(jsonContent);
        }
        [Test, Order(1)]
        public void CreateNewDFPProject()
        {
            
            string description = dfpprojectdata.Description;
            string projectNumber = dfpprojectdata.projectNumber;
           string itemTypeName = dfpprojectdata.itemTypeName;

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open DFPProject search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_dfp_project").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));           

            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(),Close.ActiveItemPage.ByCloseButton);

            // 6. Get column label dynamically and search for created DFP Project
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, "_dfp_project_number"));
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { columnLabel, projectNumber } }));

            // 7. Open created part
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, projectNumber).ByDoubleClick);
        }
    }
}