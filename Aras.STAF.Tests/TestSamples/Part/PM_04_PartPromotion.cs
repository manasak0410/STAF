using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;
using Aras.TAF.ArasInnovator.Locators.Dialogs.PromoteDialog;
using Aras.TAF.Core.NUnit.Extensions;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(4)]
    public class PartPromotion : SingleTestBase
    {
        private string partNumberColumnName, partStateColumnName;
        private PartInfo partInfo;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\Part\Resources\partinfo.json");
            string jsonContent = File.ReadAllText(jsonPath);

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));
            partStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "state"));

        }

        [Test, Order(4)]
        public void PartPromotionTest()
        {
            string partNumber = partInfo.PartNumber;

            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);


            Actor.AttemptsTo(new PromoteItemToStateInCurrentPage("Manual Release"));

            // 7.Close Active Item page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // 8.Search for part in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));

            // Verify that Part is displayed in Main Grid
            Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));

            // Assertion of state change
            var columNumber = Actor.AsksFor(MainGridState.Unfrozen.IndexOfColumn(partStateColumnName));
            Actor.ChecksThat(MainGridState.Unfrozen.CellValue(1, columNumber), Is.EqualTo("Manual Release"));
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
                actor.Execute(Select.PromoteState.WithValue(State).InDialog(dialogContainer).ByAcceptButton);

                // Wait for dialog to close
                actor.Execute(Wait.UntilQuestionIsAnswered(Presence.Of(PromoteDialogElements.Dialog(dialogContainer)).WithTimeout(ShortTimeout), x => !x)
                );

            }

        }

    }
}


