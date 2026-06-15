using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.EditChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.UiActions.ImpactMatrixActions;
using Aras.TAF.ArasInnovator12.Domain.Enums;
using Aras.TAF.ArasInnovator12.Locators;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.Contents.CommandBar;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.AddChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.CompleteChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Actions.UiActions.ActivityActions;
using Aras.TAF.ArasInnovatorBase.Actions.UiActions.ItemPageActions;
using Aras.TAF.ArasInnovatorBase.Locators;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.ArasInnovatorBase.Questions.UiQuestions.ItemPageQuestions;
using Aras.TAF.Core;
using Aras.TAF.Core.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;




namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(3)]
    public class ECOPromoteThroughAssignmentsandApprovals : SingleTestBase
    {
        private string ECOColumnName, RelationshipTabName, AssigmentsRelationshipsTab, SignoffRelationshipTab;
        private TestInfo testInfo;


        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(TestContext.CurrentContext.TestDirectory, @"DataContainer\TestSamples\TestInfo\Resources\testinfo.json");
            string jsonContent = File.ReadAllText(jsonPath);

            testInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<TestInfo>(jsonContent);
            ECOColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Express ECO", "item_number"));
            RelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Express ECO Impact Matrix"));
            AssigmentsRelationshipsTab = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Express ECO Identity"));
            SignoffRelationshipTab = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Express ECO Signoff"));
        }


        [Test, Order(3)]
        public void ECOPromoteThroughAssignmentsandApprovalsTest()
        {
            var PartNumber = testInfo.ECO.PartNumber;
            var CADDocumentNumber = testInfo.ECO.CADDocumentNumber;
            var AssignmentIdentity = testInfo.ECO.AssignmentIdentity;

            // 1.Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2.Go to Change Management -> Express ECO
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Change Management/Express ECO").BySecondaryMenu);

            // 3.Search for 'ECO', open it
            // Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ECOColumnName, testInfo.ECO.ECONumber } }));
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ECOColumnName, "ECO-00008825" } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5.Go to 'Impact Matrix' tab
            var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
         
            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);

            AddItemToImpactMatrixRelationshipChain addItemChain = new AddItemToImpactMatrixRelationshipChain();
            Actor.AttemptsTo(addItemChain.ByAddItemButton);

            // Get dialog container
            var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);

            // Search document explicitly in dialog
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { "Item Number", PartNumber } }));

            var rowNumber = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, PartNumber, "Item Number"));

            // Select item in Search Dialog:
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(rowNumber));

            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            var partNumbetRowNumber = Actor.AsksFor(RelationshipGridState.Unfrozen.IndexOfRowByValueInColumn(relationship, PartNumber, "Item Number"));

            // Select Release Option from context Menu
            var updateStateAction = new UpdateItemActionStateInImpactMatrixGridByContextMenuOnRow(ItemActionState.Release, partNumbetRowNumber);

            // Perform the action (this handles the right-click and selection internally)
            Actor.AttemptsTo(updateStateAction);

            //Click on Add Item Button in the relationship again to add CAD Document as related item
            Actor.AttemptsTo(addItemChain.ByAddItemButton);

            // Search document explicitly in dialog
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { "Item Number", CADDocumentNumber } }));

            var CADDocumentrowNumber = Actor.AsksFor(SearchDialogState.IndexOfRowByValueInColumn(dialogContainer, CADDocumentNumber, "Item Number"));

            // Select item in Search Dialog:
            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(CADDocumentrowNumber));

            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);
            var CADNumberRowNumber = Actor.AsksFor(RelationshipGridState.Unfrozen.IndexOfRowByValueInColumn(relationship, CADDocumentNumber, "Item Number"));

            // Instantiate the custom task/interaction
            updateStateAction = new UpdateItemActionStateInImpactMatrixGridByContextMenuOnRow(ItemActionState.Release, CADNumberRowNumber);

            // Perform the action (this handles the right-click and selection internally)
            Actor.AttemptsTo(updateStateAction);

            //clicks on Assignments tab in relationships panel
            Actor.AttemptsTo(Select.RelationshipTab.WithName(AssigmentsRelationshipsTab).InRelationshipsPanel(relationshipsPanel));

            relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);

            // Click on Add Item Button in the relationship to add assignment
            var additemsbutton = Actor.AsksFor(RelationshipCommandBarContent.SelectItemsButton);
            Actor.AttemptsTo(Click.On(additemsbutton));

            dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
            Actor.AttemptsTo(Wait.UntilTargetIsPresent(dialogContainer));

            //Search for User and select in search dialog
            Actor.AttemptsTo(Search.Simple.InSearchDialog(dialogContainer).With(new Dictionary<string, string> { { "Name", AssignmentIdentity } }));

            Actor.AttemptsTo(Select.Item.InSearchDialog(dialogContainer).WithRowNumber(1));

            // Return selected row from the dialog:
            Actor.AttemptsTo(Close.Dialog(dialogContainer).ByReturnSelectedButton);

            Actor.AttemptsTo(Select.Option("WIP").ForDropdownProperty("Activity").InRelationship(relationship).WithRowNumber(1));
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            //clicks on signoff tab in relationships panel
            Actor.AttemptsTo(Select.RelationshipTab.WithName(SignoffRelationshipTab).InRelationshipsPanel(relationshipsPanel));

            relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.AttemptsTo(Complete.Activity.WithLabel("Submit ECO").VotingTo("Start Work").ByVoteNowLink.OnSighOffsRelationshipOf(relationshipsPanel));

            // Close current item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            //check if the Current Step in grid matches the vote
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ECOColumnName, "ECO-00008824" } }));
            // Actor.ChecksThat(MainGridState.Unfrozen.HasItemWithValueInColumn("WIP", "Current Step"), Is.True);

            // Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            //clicks on signoff tab in relationships panel
            relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
            //Actor.AttemptsTo(Select.RelationshipTab.WithName(RelationshipTabName).InRelationshipsPanel(relationshipsPanel));
            Actor.AttemptsTo(Select.RelationshipTab.WithName(SignoffRelationshipTab).InRelationshipsPanel(relationshipsPanel));
            relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);


            //Actor.AttemptsTo(Complete.Activity.WithLabel("WIP").VotingTo("Sign for Design").ByVoteNowLink.OnSighOffsRelationshipOf(relationshipsPanel));
            /*   var dialogsContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
               var wfDialog = Aras.TAF.ArasInnovatorBase.Locators.Dialogs.WfActivityCompletionDialogElements.Dialog(dialogsContainer);
               Actor.AttemptsTo(Set.NewValue("Innovator").ForProperty("esignature").OnForm(wfDialog));*/

            var completeActivity =
      new CompleteActivityWithLabelVotingToByVoteNowLinkOnSighOffsRelationship(
          relationshipsPanel,
          "WIP",                 // activity label
          "Sign for Design",    // vote path
          "Approved",           // comments
          "innovator",          // password
          false                 // isErrorExpected
      );
            // Save parent item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

        }

    }
}

