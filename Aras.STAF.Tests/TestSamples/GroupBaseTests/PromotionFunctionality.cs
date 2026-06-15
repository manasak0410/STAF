using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator.Locators.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture]
    [Order(4)]
    public class PromotionFunctionality : GroupingTestBase
    {
        private PartInfo partInfo;
        private Document documentData;
        private AMR amrData;

        private string partNumberColumnName;
        private string partStateColumnName;

        private string docNumberColumnName;
        private string docStateColumnName;
       

        private string amrNumberColumnName;
        private string amrStateColumnName;

        private static string generatedAMRNumber;

        protected override void InitTestData()
        {
            // Part JSON
            string partJsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Part\Resources\partinfo.json");

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(
                File.ReadAllText(partJsonPath));

            // Document JSON
            string docJsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Document\Resources\documentdata.json");

            documentData = Newtonsoft.Json.JsonConvert.DeserializeObject<Document>(
                File.ReadAllText(docJsonPath));

            // AMR JSON
            string amrJsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\amr\Resources\amrdata.json");

            // Grid Labels
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));


            partStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "state"));


            docNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "item_number"));


            docStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "state"));


            amrData = Newtonsoft.Json.JsonConvert.DeserializeObject<AMR>(File.ReadAllText(amrJsonPath));


            amrNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_amr", "item_number"));


            amrStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_amr", "state"));
        }

        [Test]
        [Order(1)]
        public void PartPromotionTest()
        {
            PromoteItem(
                "Design/Part",
                partNumberColumnName,
                partStateColumnName,
                partInfo.PartNumber,
                partInfo.ToState);
        }

        [Test]
        [Order(2)]
        public void DocumentPromotionTest()
        {
            PromoteItem(
                "Design/Document",
                docNumberColumnName,
                docStateColumnName,
                documentData.DocumentNumber,
                documentData.ToState);
        }

        private void PromoteItem(
            string tocPath,
            string numberColumn,
            string stateColumn,
            string itemNumber,
            string targetState,
              bool verifyStateInGrid = true)
        {
            // Open Navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // Open Search
            Actor.AttemptsTo(
                Open.SearchPanel.OfTocItemWithPath(tocPath).ByLoupeIcon);

            // Search Item
            Actor.AttemptsTo(
                Search.Simple.InMainGrid.With(
                    new Dictionary<string, string>
                    {
                        { numberColumn, itemNumber }
                    }));

            // Open Item
            Actor.AttemptsTo(
                Open.Item.InMainGrid.WithRowNumber(1).ForView);

            // Promote
            Actor.AttemptsTo(
                new PromoteItemToStateInCurrentPage(targetState));

            // Close Item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // Re-search
            Actor.AttemptsTo(
                Search.Simple.InMainGrid.With(
                    new Dictionary<string, string>
                    {
                        { numberColumn, itemNumber }
                    }));

            // Verify
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));
            if (verifyStateInGrid)
            {
                var columnNumber =
                    Actor.AsksFor(
                        MainGridState.Unfrozen.IndexOfColumn(stateColumn));

                Actor.ChecksThat(
                    MainGridState.Unfrozen.CellValue(1, columnNumber),
                    Is.EqualTo(targetState));
            }
        }

        [Test]
        [Order(3)]
        public void CreateAMRTest()
        {
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_amr").BySecondaryMenu);

            Actor.AttemptsTo(
                TAF.ArasInnovator.Actions.Chains.CreateChains.Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);


            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(Set.NewValue(amrData.DFPProject).ForProperty("_dfp_project").OnForm(form));
            Actor.AttemptsTo(Set.NewValue(amrData.Description).ForProperty("_description").OnForm(form));

            Actor.AttemptsTo(TAF.ArasInnovator12.Actions.Chains.SaveChains.Save.OpenedItem.ByDoneButton());

            generatedAMRNumber = Actor.AsksFor(ItemPageState.FieldValue("item_number")).ToString();

            Console.WriteLine($"Generated AMR Number: {generatedAMRNumber}");

            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);
        }

        [Test]
        [Order(4)]
        public void AMRPromotionTest()
        {
            PromoteItem(
                "Design/d_amr",
                amrNumberColumnName,
                amrStateColumnName,
                generatedAMRNumber,
                amrData.ToState,
                false);

            // Open promoted AMR
            Actor.AttemptsTo(
                Open.Item.InMainGrid.WithRowNumber(1).ForView);

            // Verify state from Item Page
            Actor.ChecksThat(
                TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue("state"),
                Is.EqualTo(amrData.ToState));
        }

        public class PromoteItemToStateInCurrentPage : ActionUnit
        {
            protected string State { get; }

            public override string Name =>
                FormattableString.Invariant(
                    $"Promote current item to '{State}' state");

            public PromoteItemToStateInCurrentPage(string state)
            {
                State = state;
            }

            protected override void ExecuteAttemptsTo(IInnerActorFacade actor)
            {
                Guard.ForNull(actor, nameof(actor));

                actor.Execute(
                    Open.Dialog.Promote.ForItem.OpenedInPage.ByCommandBarButton());

                var dialogContainer =
                    actor.AsksFor(ItemPageContent.DialogsContainer);

                actor.Execute(
                    Select.PromoteState
                        .WithValue(State)
                        .InDialog(dialogContainer)
                        .ByAcceptButton);

                actor.Execute(
                    Wait.UntilQuestionIsAnswered(
                        Presence.Of(
                            PromoteDialogElements.Dialog(dialogContainer))
                            .WithTimeout(ShortTimeout),
                        x => !x));
            }
        }
    }
}