using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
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

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class EditDFPProject : SingleTestBase
    {
        private string projectnumberColumnName;
        
        private const string projectNumberProperty = "_dfp_project_number";
        private const string descriptionProperty = "_description";
        private DFPProject dfpprojectdata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\DFPProject\Resources\dfpprojectdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            dfpprojectdata = Newtonsoft.Json.JsonConvert.DeserializeObject<DFPProject>(jsonContent);
        }
        [Test, Order(2)]
        public void DFPProjectEditTest()
        {
            // 🔹 Use unique DFP Project number
            string projectNumber = dfpprojectdata.projectNumber;
            string description = "dfp project edited";
            projectnumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_dfp_project", "_dfp_project_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open DFP Project search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_dfp_project").BySecondaryMenu);

            // 3.Search for 'DFP Project', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { projectnumberColumnName, projectNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);       
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // Search for DFP Project in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { projectnumberColumnName, projectNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, BaseWait.UntilDocumentIsLoaded);

            Actor.ChecksThat(
               TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(descriptionProperty), Is.EqualTo(description.ToUpper()));
            
        }
    }
}