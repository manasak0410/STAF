using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Locators.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.WaitChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(3)]
    public class AMRPromotion : SingleTestBase
    {
        private string AMRNumberColumnName, AMRStateColumnName;
        private string AMRStateProperty = "state";
        private AMR AMRData;

        protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
                  TestContext.CurrentContext.TestDirectory,
                  @"DataContainer\TestSamples\amr\Resources\amrdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            AMRData = Newtonsoft.Json.JsonConvert.DeserializeObject<AMR>(jsonContent);
            AMRNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_amr", "item_number"));
            AMRStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_amr", "state"));

        }


        [Test, Order(3)]
        public void AMRPromotionTest()
        {
            string AMRNumber = CreateAMR.GeneratedAMRNumber;

            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Design -> d_amr
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_amr").ByLoupeIcon);

            // 3.Search for 'AMR', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { AMRNumberColumnName, AMRNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            //calling PromoteItemToStateInCurrentPage method to promote AMR to Manual Release state
            Actor.AttemptsTo(new PromoteItemToStateInCurrentPage(AMRData.ToState));

            // Close Active Item page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // Search for AMR in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { AMRNumberColumnName, AMRNumber } }));

            // Verify that AMR is displayed in Main Grid
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            // Assertion of state change
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(AMRStateProperty), Is.EqualTo(AMRData.ToState));
           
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
                    Select.PromoteState.WithValue(State)
                        .InDialog(dialogContainer)
                        .ByAcceptButton
                );

                // Wait for dialog to close
                actor.Execute(
                    Wait.UntilQuestionIsAnswered(
                        Presence.Of(PromoteDialogElements.Dialog(dialogContainer))
                            .WithTimeout(ShortTimeout),
                        x => !x
                    )
                );
            }






        }

    }
}


