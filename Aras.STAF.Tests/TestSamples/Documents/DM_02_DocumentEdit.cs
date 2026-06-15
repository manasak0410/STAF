using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.WaitChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Models.TocModel;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class DocumentEdit : SingleTestBase
    {
        private string docNumberColumnName;
        private const string itemNumberProperty = "item_number";
        private const string nameProperty = "name";
        private const string descriptionProperty = "description";

        public object viewForm { get; private set; }

        private Document documentdata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Document\Resources\documentdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            documentdata = Newtonsoft.Json.JsonConvert.DeserializeObject<Document>(jsonContent);

        }

        [Test, Order(2)]
        public void DocumentEditTest()
        {
            // 🔹 Use unique Document number
            string docNumber = documentdata.DocumentNumber;

            string docName = "TAF Document edited";
            string description = "Created via automation edited";
            docNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "item_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Document search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Document").BySecondaryMenu);

            // 3.Search for 'Document', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { docNumberColumnName, docNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            //  Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(Set.NewValue(docName).ForProperty(nameProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(description).ForProperty(descriptionProperty).OnForm(form));

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // Search for Document in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { docNumberColumnName, docNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, Wait.UntilDocumentIsLoaded);


            // Assertion of changes           
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(nameProperty), Is.EqualTo(docName.ToUpper()));
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(descriptionProperty), Is.EqualTo(description.ToUpper()));

        }
    }
}