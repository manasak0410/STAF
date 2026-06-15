using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Locators.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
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
    public class DFPProjectPromotion : SingleTestBase
    {
        private string projectnumberColumnName, DFPProjectLCStateColumn;
               private DFPProject dfpprojectdata;

        protected override void InitTestData()
        {
            projectnumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_dfp_project", "_dfp_project_number"));
            DFPProjectLCStateColumn = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_dfp_project", "_status_at_import"));
            string jsonPath = Path.Combine(
               TestContext.CurrentContext.TestDirectory,
               @"DataContainer\TestSamples\DFPProject\Resources\dfpprojectdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            dfpprojectdata = Newtonsoft.Json.JsonConvert.DeserializeObject<DFPProject>(jsonContent);


        }

        [Test, Order(3)]
        public void DFPProjectPromotionTest()
        {
            string projectNumber = dfpprojectdata.projectNumber;
           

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

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            //calling PromoteItemToStateInCurrentPage method to promote DFP project to Active state
            Actor.AttemptsTo(new PromoteItemToStateInCurrentPage(dfpprojectdata.ToActiveState));

            // Close Active Item page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // Search for DFP Project in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { projectnumberColumnName, projectNumber } }));

            // Verify that AMR is displayed in Main Grid
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);
            
            ////calling PromoteItemToStateInCurrentPage method to promote DFP Project to complete state
            Actor.AttemptsTo(new PromoteItemToStateInCurrentPage(dfpprojectdata.ToCompleteState));

            // Close Active Item page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // Search for DFP Project in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { projectnumberColumnName, projectNumber } }));

            // Verify that DFP Project is displayed in Main Grid
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            // Assertion of state change
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(DFPProjectLCStateColumn), Is.EqualTo(dfpprojectdata.ToCompleteState));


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


