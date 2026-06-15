using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.ApplyChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.Contents;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.DI;
using Aras.TAF.Core.NUnit.Extensions;
using Ninject;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using Aras.TAF.ArasInnovatorBase.Domain.Attributes;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Close = Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains.Close;
using Delete = Aras.TAF.ArasInnovatorBase.Actions.Chains.DeleteChains.Delete;
using LocaleKeys = Aras.TAF.ArasInnovator12.Domain.Locale.Innovator.LocaleKeys;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.CoreSmokeTests
{
	[TestFixture]
	public class S_1_015_DeletingObjects : SingleTestBase
	{
		#region SetUp & TearDown

		private readonly string dataContainer = Path.Combine("DataContainer", "CoreSmoke", "S_1_015");
		private const string AmlSetupFileName = "S_1_015_Setup.xml";
		private const string AmlSetupItemInstanceFileName = "S_1_015_ItemType_Setup.xml";
		private const string AmlCleanupFileName = "S_1_015_Cleanup.xml";

		private readonly Dictionary<string, string> replacementMap = new Dictionary<string, string>();

		private const string ItemTypeName = "S015 Chair";
		private const string ChairNumberProperty = "chair_number";
		private static string chairNumberColumnLabel;
		private string oakTypeValue, birchTypeValue, mapleTypeValue;

		protected override TestDataProvider InitTestDataProvider()
		{
			return TestDataProviderFactory.GetDataProvider(Path.Combine(dataContainer, "Resources"), Settings.CultureInfo);
		}

		protected override void RunSetUpAmls()
		{
			oakTypeValue = TestData.Get("oakTypeValue");
			birchTypeValue = TestData.Get("birchTypeValue");
			mapleTypeValue = TestData.Get("mapleTypeValue");
			replacementMap.Add("{oakTypeValue}", oakTypeValue);
			replacementMap.Add("{birchTypeValue}", birchTypeValue);
			replacementMap.Add("{mapleTypeValue}", mapleTypeValue);
			replacementMap.Add("{LocaleLabel}", TestData.Get("LocaleLabel"));
			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(Path.Combine(dataContainer, AmlSetupFileName), replacementMap));
			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(Path.Combine(dataContainer, AmlSetupItemInstanceFileName), replacementMap));
		}

		protected override void InitTestData()
		{
			chairNumberColumnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(ItemTypeName, ChairNumberProperty));
		}

		protected override void RunTearDownAmls()
		{
			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(Path.Combine(dataContainer, AmlCleanupFileName), replacementMap));
		}

		protected override void InitActor()
		{
			Actor = SystemActor.AttemptsTo(Create.Actor(UserType.RegularUser));
			replacementMap.Add("{userAliasId1}", Actor.ActorInfo.AliasId);
		}

		#endregion

		[Test]
		[InnovatorVersionCategory(InnovatorVersion.I14)]

		#region Description

		[Description(@"
			Deleting Objects
			S-1-015
			Precondition:
				a.	Log into Innovator as jwoods/jwoods
				b.	Open and Pin Navigation Panel

			1.	Delete items
				a.	Hover over a Chairs in TOC. Click loupe icon. Click Run Search 
				b.	Select the first Chair Item -> RMB -> choose Delete All Versions
				c.	Click OK in delete dialog
				d.	Click 'Run Search'
					i.	Verify that the object was deleted
				e.	Select a Chair Item -> RMB -> choose Delete All Versions
				f.	Click Cancel in delete dialog
					i.	Verify that item is not deleted.
				g.	Click on any Item and then press Ctrl+A (Mac OS: Cmd+A) on keyboard -> RMB > choose Delete All Versions. 
					Click Yes for All button.
				h.	Click 'Run Search'
					i.	Verify that the objects are deleted
						Note: Item can be deleted only if it is unclaimed.
				i.	Close tabs
		")]

		#endregion

		public void S_1_015_DeletingObjectsTest()
		{
			Ioc.Container.Get<S_1_015_DeletingObjects_I14>().Invoke(Actor);
		}

		internal class S_1_015_DeletingObjects_I14
		{
			public void Invoke(IActorFacade<IUserInfo> actor)
			{
				//Precondition
				actor.AttemptsTo(Open.NavigationPanel,
					Pin.NavigationPanel);

				//a
				actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath(ItemTypeName).ByLoupeIcon,
					Search.WithCurrentSearchCriteria.InMainGrid);

				actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(6));

				//b,c,d
				actor.AttemptsTo(Delete.Item.InMainGrid.WithValueInCell(chairNumberColumnLabel, "1K3A").ByContextMenu,
					Search.WithCurrentSearchCriteria.InMainGrid);

				actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(5));
				actor.ChecksThat(MainGridState.Unfrozen.HasItemWithValueInColumn("1K3A", chairNumberColumnLabel), Is.False);

				//e
				actor.AttemptsTo(Select.Item.InMainGrid.WithValueInColumn(chairNumberColumnLabel, "1K9A"));

				var rowNumber = actor.AsksFor(MainGridState.IndexOfSelectedRow);
				actor.AttemptsTo(Open.Dialog.ConfirmItemDelete.OnRowInMainGrid(rowNumber));

				//f
				var dialogContainer = actor.AsksFor(SearchPanelContent.DialogsContainer);
				actor.AttemptsTo(Close.ConfirmItemDeleteDialog(dialogContainer).ByCancelButton);

				actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(5));

				//g, h
				actor.AttemptsTo(Select.MultipleItems.InMainGrid.ByCtrlA,
					Delete.SelectedItems.InMainGrid.ByContextMenu.ConfirmingAll,
					Search.WithCurrentSearchCriteria.InMainGrid);

				actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(0));

				//i
				actor.AttemptsTo(Close.Tab.Current);
			}
		}
	}
}
