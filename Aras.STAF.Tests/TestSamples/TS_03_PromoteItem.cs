using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.WaitChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.ApplyChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Domain.Attributes;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Locators.Dialogs.PromoteDialog;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
	[TestFixture]
	public class TS_03_PromoteItem : SingleTestBase
	{
		private const string AmlFolder = @"DataContainer\TestSamples\TS_03\";
		private readonly string amlSetupPath = Path.Combine(AmlFolder, "TS_03_Setup.xml");
		private readonly string amlCleanupPath = Path.Combine(AmlFolder, "TS_03_Cleanup.xml");
		private const string UniqueIdCad = "0003", TestPostfix = "0003";
		private const string cad1Label = "Cad_01_" + TestPostfix;
		private string cadNumberColumnName, cadStateColumnName;
		private readonly Dictionary<string, string> replacementMap = new Dictionary<string, string>();
		private static string promoteDialogTitle, releasedStatusLabelPromoteDialog, releasedStatusLabel;

		#region Setup and Teardown
		protected override TestDataProvider InitTestDataProvider()
		{
			return TestDataProviderFactory.GetDataProvider(Path.Combine(AmlFolder, "Resources"), Settings.CultureInfo);
		}

		protected override void RunSetUpAmls()
		{
			replacementMap.Add("{uniqueIdCad}", UniqueIdCad);
			replacementMap.Add("{testPostfix}", TestPostfix);
			replacementMap.Add("{userAliasId}", Actor.ActorInfo.AliasId);

			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(amlSetupPath, replacementMap));
		}

		protected override void InitTestData()
		{
			cadNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("CAD", "item_number"));
			cadStateColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("CAD", "current_state"));
			promoteDialogTitle = TestData.Get("PromoteDialogTitle");
			releasedStatusLabelPromoteDialog = TestData.Get("ReleasedStatusLabelPromoteDialog");
			releasedStatusLabel = TestData.Get("ReleasedStatusLabel");
		}

		protected override void RunTearDownAmls()
		{
			SystemActor.AttemptsTo(Apply.Aml.WithPermissions(UserType.Root).
										FromParameterizedFile(amlCleanupPath, replacementMap));
		}
		#endregion

		[Test]
		[InnovatorVersionCategory(InnovatorVersion.I14_0_6)]
		#region Description
		[Description(@"
			Precondition:
				1. Login to Innovator.
				2. Create 'Cad_01' item with Assigned Creator 'Innovator Admin'

			Steps:
				1. Open and Pin navigation panel.
				2. Go to Documents -> CAD Documents
				3. Search for 'Cad_01', open it
					Verify 'State' field is equal to 'Preliminary'
				4. Click 'Promote' button and wait for dialog title contains 'Promote' text
				5. Select 'Released' state
				6. Close Item page
					Verify that 'Cad_01' has 'Released' value in 'State' column on Main Grid 

			Postcondition:
				1. Logout from Innovator.
				2. Remove 'Cad_01' item. 
		")]
		#endregion
		public void TS_03_PromoteItemTest()
		{
			// 1.Open and Pin navigation panel.
			Actor.AttemptsTo(
				 Open.NavigationPanel,
				 Pin.NavigationPanel
			 );

			// 2.Go to Documents -> CAD Documents
			Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Document/CAD").ByLoupeIcon);

			// 3.Search for 'Cad_01', open it
			Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { cadNumberColumnName, cad1Label } }));
			Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

			// Verify 'State' field is equal to 'Preliminary'
			Actor.ChecksThat(ItemPageState.FieldValue("state"), Is.EqualTo("Preliminary"));

			// 4.Click 'Promote' button and wait for dialog title contains 'Promote' text
			Actor.AttemptsTo(Open.Dialog.Promote.ForItem.OpenedInPage.ByCommandBarButton());
			var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
			Actor.AttemptsTo(Wait.UntilQuestionIsAnswered(TextContent.Of(PromoteDialogElements.Title(dialogContainer)),
				a => a.Contains(promoteDialogTitle)));

			// 5.Select 'Released' state
			Actor.AttemptsTo(Select.PromoteState.WithValue(releasedStatusLabelPromoteDialog).InDialog(dialogContainer).ByDoubleClick);
			Actor.AttemptsTo(Wait.UntilQuestionIsAnswered(ItemPageState.FieldValue("state"),
				s => s.Equals(releasedStatusLabel)));

			// 6.Close Item page
			Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

			// Verify that 'Cad_01' has 'Released' value in 'State' column on Main Grid
			Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { cadNumberColumnName, cad1Label } }));
			var columNumber = Actor.AsksFor(MainGridState.Unfrozen.IndexOfColumn(cadStateColumnName));
			Actor.ChecksThat(MainGridState.Unfrozen.CellValue(1, columNumber), Is.EqualTo(releasedStatusLabel));
		}
	}
}
