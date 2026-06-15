using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Locators.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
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
    [TestFixture, Order(4)]
    public class DocumentPromotion : SingleTestBase
    {
        private string docNumberColumnName, docStateColumnName;

        private Document documentdata;



        protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Document\Resources\documentdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            documentdata = Newtonsoft.Json.JsonConvert.DeserializeObject<Document>(jsonContent);
            docNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "item_number"));
            docStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Document", "state"));

        }


        [Test, Order(4)]
        public void PartPromotionTest()
        {
            string docNumber = documentdata.DocumentNumber;

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Go to Design -> Document
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Document").ByLoupeIcon);


            // 3.Search for 'Document', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { docNumberColumnName, docNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);


            Actor.AttemptsTo(new PromoteItemToStateInCurrentPage(documentdata.ToState));

            // 7.Close Active Item page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // 8.Search for document in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { docNumberColumnName, docNumber } }));

            // Verify that Document is displayed in Main Grid
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));

            var columNumber = Actor.AsksFor(MainGridState.Unfrozen.IndexOfColumn(docStateColumnName ));
            Actor.ChecksThat(MainGridState.Unfrozen.CellValue(1, columNumber), Is.EqualTo(documentdata.ToState));
        }
        public class PromoteItemToStateInCurrentPage : ActionUnit
        {
            protected string State { get; }

            public override string Name =>
                FormattableString.Invariant($"Promote current item to '{State}' state");

            public PromoteItemToStateInCurrentPage(string state)
            {
                State = state;
            }

            protected override void ExecuteAttemptsTo(IInnerActorFacade actor)
            {
                Guard.ForNull(actor, nameof(actor));

                // Open Promote dialog
                actor.Execute(
                    Open.Dialog.Promote.ForItem.OpenedInPage.ByCommandBarButton()
                );

                var dialogContainer = actor.AsksFor(ItemPageContent.DialogsContainer);

                // Select state and accept
                actor.Execute(
                    Select.PromoteState.WithValue(State).InDialog(dialogContainer).ByAcceptButton);

                // Wait for dialog to close
                actor.Execute( Wait.UntilQuestionIsAnswered(
                        Presence.Of(PromoteDialogElements.Dialog(dialogContainer))
                            .WithTimeout(ShortTimeout),x => !x ) );
            }

        }

    }
}


