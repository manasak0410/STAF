using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.ExpandChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.ApplyChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Domain.Attributes;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Aras.TAF.ArasInnovatorBase.Models.TreeModel;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Clear = Aras.TAF.ArasInnovatorBase.Actions.Chains.ClearChains.Clear;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
	[TestFixture]
	public class TS_02_Relationship : SingleTestBase
	{
		private const string AmlFolder = @"DataContainer\TestSamples\TS_02\";
		private readonly string amlSetupPath = Path.Combine(AmlFolder, "TS_02_Setup.xml");
		private readonly string amlCleanupPath = Path.Combine(AmlFolder, "TS_02_Cleanup.xml");
		private const string UniqueIdPart = "0002", TestPostfix = "0002";
		private readonly Dictionary<string, string> replacementMap = new Dictionary<string, string>();
		private TreeStructureModel expectedExpandedTreeSturcture;
		private const string part1Label = "Part_01_" + TestPostfix;
		private const string part2Label = "Part_02_" + TestPostfix;
		private const string part3Label = "Part_03_" + TestPostfix;
		private const string part4Label = "Part_04_" + TestPostfix;
		private const string part5Label = "Part_05_" + TestPostfix;
		private const string part6Label = "Part_06_" + TestPostfix;
		private const string part6Name = "Part_06_Name_" + TestPostfix;
		private string partNumberColumnName, partNameColumnName, bomRelationshipTabName, bomStructureRelationshipTabName;

		#region Setup and Teardown
		protected override void RunSetUpAmls()
		{
			replacementMap.Add("{uniqueIdPart}", UniqueIdPart);
			replacementMap.Add("{testPostfix}", TestPostfix);
			replacementMap.Add("{userAliasId}", Actor.ActorInfo.AliasId);

			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(amlSetupPath, replacementMap));
		}

		protected override void InitTestData()
		{
			partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));
			partNameColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "name"));
			bomRelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Part BOM"));
			bomStructureRelationshipTabName = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab("Part MultiLevel BOM"));

			var expandedTreeNodes = new List<TreeNodeModel>
			{
				new TreeNodeModel {Label = part2Label, Level = 0},
				new TreeNodeModel 
				{
					Label = part3Label, Level = 0,
					Children = new List<TreeNodeModel> 
					{
						new TreeNodeModel 
						{
							Label = part4Label, Level = 1,
							Children = new List<TreeNodeModel>
							{
								new TreeNodeModel
								{
									Label = part5Label, Level = 2
								}
							}
						}
					}
				},
				new TreeNodeModel {Label = part6Label, Level = 0}
			};

			expectedExpandedTreeSturcture = new TreeStructureModel(expandedTreeNodes);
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
				2. Create Part_01 with the following structure of related items:
					Part_01
						-Part_02
						-Part_03
							-Part_04
								-Part_05

			Steps:
				1. Open and Pin navigation panel.
				2. Go to Design -> Parts
				3. Search for 'Part_01', open it
				4. Click 'Edit' button
				5. Go to 'BOM' tab
				6. Click 'New Part' button
				7. Fill fields: 
					Part Number: Part_06
					Name: Part_06_Name
				8. Click Done button
				9. Go to 'BOM Structure' tab
					Verify TGV structure is the following:
					Part_01
						-Part_02
						-Part_03
							-Part_04
								-Part_05
						-Part_06
				10. Close Item Page
				11. Perform Search in Main Grid
				12. Select 'Part_01' part
				13. Delete selected part: RMB -> More -> Delete -> Delete All Versions -> Click Delete button in the opened dialog.
					Verify that 'Part_01' is not displayed in the Main Grid

			Postcondition:
				1. Logout from Innovator
				2. Remove created parts
		")]
		#endregion
		public void TS_02_RelationshipTest()
		{
			// 1.Open and Pin navigation panel.
			Actor.AttemptsTo(
				Open.NavigationPanel,
				Pin.NavigationPanel
			);

			// 2.Go to Design -> Parts
			Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

			// 3.Search for 'Part_01', open it
			Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, part1Label } }));

			// 4.Click 'Edit' button
			Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

			// 5.Go to 'BOM' tab
			var relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);

			Actor.AttemptsTo(Select.RelationshipTab.WithName(bomRelationshipTabName).InRelationshipsPanel(relationshipsPanel));

			// 6.Click 'New Part' button
			Actor.AttemptsTo(Create.Relationship.InRelationshipsPanel(relationshipsPanel).ViaCreateItem());

			// 7.Fill fields
			Actor.AttemptsTo(Set.NewValue(part6Label).ForStringPropertyInCell(3, partNumberColumnName).OfRelationshipGrid(relationshipsPanel));
			Actor.AttemptsTo(Set.NewValue(part6Name + TestPostfix).ForStringPropertyInCell(3, partNameColumnName).OfRelationshipGrid(relationshipsPanel));

			// 8.Click Done button
			Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

			// 9.Go to 'BOM Structure' tab
			relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);
			Actor.AttemptsTo(Select.RelationshipTab.WithName(bomStructureRelationshipTabName).InRelationshipsPanel(relationshipsPanel));

			// Verify TGV structure
			Actor.AttemptsTo(Expand.TgvStructure.ByGrowButton);

			Actor.ChecksThat(RelationshipGridState.TgvStructure, x => Assert.That(x, Is.EqualTo(expectedExpandedTreeSturcture),
								FormattableString.Invariant($"\nExpected:\n {expectedExpandedTreeSturcture.ToReportString()}; \nbut was:\n {x.ToReportString()}")));

			// 10.Close Item Page
			Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

			// 11.Perform Search in Main Grid
			Actor.AttemptsTo(Clear.SearchCriteria.InMainGrid);
			Actor.AttemptsTo(Search.WithCurrentSearchCriteria.InMainGrid);

			// 12.Select 'Part_01' part
			Actor.AttemptsTo(Select.Item.InMainGrid.WithValueInColumn(partNumberColumnName, part1Label));

			// 13.Delete selected part: RMB->More->Delete->Delete All Versions->Click Delete button in the opened dialog.
			var rowNumber = Actor.AsksFor(MainGridState.IndexOfSelectedRow);
			var dialogContainer = Actor.AsksFor(SearchPanelContent.DialogsContainer);
			Actor.AttemptsTo(Open.Dialog.ConfirmItemDelete.OnRowInMainGrid(rowNumber),
							Close.ConfirmItemDeleteDialog(dialogContainer).ByOkButton);

			// Verify that 'Part_01' is not displayed in the Main Grid
			Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, part1Label } }));
			Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(0));
		}
	}
}
