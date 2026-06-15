using Aras.TAF.ArasInnovator.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator.Questions.States.Chains.Localization;
using Aras.TAF.ArasInnovator12.Actions.Chains.AddChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.ExpandChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovator12.Locators.NavigationPanel;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.ApplyChains;
using Aras.TAF.ArasInnovatorBase.Domain.Attributes;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Locators;
using Aras.TAF.ArasInnovatorBase.Models.ItemTypeModels;
using Aras.TAF.ArasInnovatorBase.Models.RelationshipsPanelModel;
using Aras.TAF.ArasInnovatorBase.Models.TocModel;
using Aras.TAF.ArasInnovatorBase.Questions.Contents;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LocaleKeys = Aras.TAF.ArasInnovator.Domain.Locale.Innovator.LocaleKeys;

namespace Aras.STAF.Tests.CoreSmokeTests
{
	[TestFixture]
	public class S_1_010_ItemType : SingleTestBase
	{
		#region SetUp & TearDown

		private readonly string dataContainer = Path.Combine("DataContainer", "CoreSmoke", "S_1_010");
		private ItemTypeModel chairItemType;
		private System.Drawing.Size smallIconSize, largeIconSize;

		private List<ItemTypePropertyModel> itemProperties;

		private ItemTypePropertyModel woodTypeProperties,
									chairNumberProperties,
									paintColorProperties,
									dateCreatedProperties,
									blueprintProperties,
									woodTypePropertyTestData,
									chairNumberPropertyTestData,
									paintColorPropertyTestData;

		private List<(string RelationshipName, string DataItemType, string Value)> relatedItemData;
		private readonly Dictionary<string, string> replacementMap = new Dictionary<string, string>();
		private List<string> expectedColumnNames;
		private static Dictionary<string, string> formData;
		private static Dictionary<string, string> relationshipPropertiesExpectedLabels;

		private string openIconProperty;
		private string largeIconProperty;
		private string shopWorkersIdentity;
		private string shopWorkersPermission;
		private string chairLifeCycle;
		private string chairWorkflow;
		private string administrationLabel;
		private string itemTypeLabel;
		private string createNewOption;
		private string searchOption;
		private string accessFieldLabel;
		private string nameProperty;
		private string labelProperty;
		private string pluralLabelProperty;

		private const string ItemName = "ChairItemTypeTest";
		private const string PropertyItemName = "Property";
		private const string WoodTypeProperty = "wood_type";
		private const string ChairNumberProperty = "chair_number";
		private const string PaintColorProperty = "paint_color";
		private const string DateCreatedProperty = "date_created";
		private const string BlueprintProperty = "blueprint";

		private RelationshipsPanel relationshipsPanel;

		protected override void InitActor()
		{
			base.InitActor();
			replacementMap.Add("{userAliasId}", Actor.ActorInfo.AliasId);
		}

		protected override void InitTestData()
		{
			openIconProperty = "open_icon";
			largeIconProperty = "large_icon";
			nameProperty = "name";
			labelProperty = "label";
			pluralLabelProperty = "label_plural";
			administrationLabel = TestData.Get("AdministrationLabel");
			itemTypeLabel = TestData.Get("ItemTypeLabel");

			chairItemType = new ItemTypeModel(ItemName)
			{
				SingularLabel = TestData.Get<ItemTypeModel>(ItemName).SingularLabel,
				PluralLabel = TestData.Get<ItemTypeModel>(ItemName).PluralLabel,
				SmallIcon = "Action.svg",
				LargeIcon = "Action.svg"
			};

			smallIconSize = new System.Drawing.Size
			{ Height = 16, Width = 16 };

			largeIconSize = new System.Drawing.Size
			{ Height = 32, Width = 32 };

			woodTypeProperties = new ItemTypePropertyModel(WoodTypeProperty)
			{
				Label = woodTypePropertyTestData.Label,
				DataType = PropertyDataType.List,
				DataSource = woodTypePropertyTestData.DataSource,
				Required = true
			};

			chairNumberProperties = new ItemTypePropertyModel(ChairNumberProperty)
			{
				Label = chairNumberPropertyTestData.Label,
				DataType = PropertyDataType.Sequence,
				DataSource = chairNumberPropertyTestData.DataSource
			};

			paintColorProperties = new ItemTypePropertyModel(PaintColorProperty)
			{
				Label = paintColorPropertyTestData.Label,
				DataType = PropertyDataType.Color_List,
				DataSource = paintColorPropertyTestData.DataSource,
				Required = true
			};

			dateCreatedProperties = new ItemTypePropertyModel(DateCreatedProperty)
			{
				Label = TestData.Get<ItemTypePropertyModel>(DateCreatedProperty).Label,
				DataType = PropertyDataType.Date,
				Pattern = TestData.Get<ItemTypePropertyModel>(DateCreatedProperty).Pattern,
				Required = true
			};

			blueprintProperties = new ItemTypePropertyModel(BlueprintProperty)
			{
				Label = TestData.Get<ItemTypePropertyModel>(BlueprintProperty).Label,
				DataType = PropertyDataType.Item,
				DataSource = "File"
			};

			itemProperties = new List<ItemTypePropertyModel>(new[]
			{
				woodTypeProperties,
				chairNumberProperties,
				paintColorProperties,
				dateCreatedProperties,
				blueprintProperties
			});

			relatedItemData = new List<(string RelationshipName, string DataItemType, string Value)>()
			{
				("ItemType Life Cycle", "Life Cycle Map", chairLifeCycle),
				("Allowed Workflow", "Workflow Map", chairWorkflow),
				("Can Add", "Identity", shopWorkersIdentity),
				("Allowed Permission", "Permission", shopWorkersPermission)
			};

			var columnWithItemPickerNameExtension = " [...]";

			expectedColumnNames = new List<string>
			{
				woodTypeProperties.Label, chairNumberProperties.Label, paintColorProperties.Label,
				dateCreatedProperties.Label + columnWithItemPickerNameExtension,
				blueprintProperties.Label + columnWithItemPickerNameExtension
			};

			createNewOption = string.Format(Settings.CultureInfo,
											Actor.AsksFor(LocaleState.LabelOf.SecondaryMenuOption(
															LocaleKeys.Innovator.SecondaryMenu.CreateNew)),
											chairItemType.SingularLabel);

			searchOption = string.Format(Settings.CultureInfo,
										Actor.AsksFor(LocaleState.LabelOf.SecondaryMenuOption(
														LocaleKeys.Innovator.SecondaryMenu.Search)),
										chairItemType.PluralLabel);

			accessFieldLabel = Actor.AsksFor(LocaleState.LabelOf.FieldLabelOnTocEditor(LocaleKeys.Innovator.TocEditor.Access));

			formData = new Dictionary<string, string>() {
				{ nameProperty, ItemName },
				{ labelProperty, chairItemType.SingularLabel },
				{ pluralLabelProperty, chairItemType.PluralLabel },
				{ openIconProperty, chairItemType.SmallIcon },
				{ largeIconProperty, chairItemType.LargeIcon } };

			relationshipPropertiesExpectedLabels = new Dictionary<string, string>() {
				{ BlueprintProperty, blueprintProperties.Label },
				{ ChairNumberProperty, chairNumberProperties.Label },
				{ DateCreatedProperty, dateCreatedProperties.Label },
				{ PaintColorProperty, paintColorProperties.Label },
				{ WoodTypeProperty, woodTypeProperties.Label } };
		}

		protected override void RunSetUpAmls()
		{
			woodTypePropertyTestData = TestData.Get<ItemTypePropertyModel>(WoodTypeProperty);
			chairNumberPropertyTestData = TestData.Get<ItemTypePropertyModel>(ChairNumberProperty);
			paintColorPropertyTestData = TestData.Get<ItemTypePropertyModel>(PaintColorProperty);

			shopWorkersIdentity = TestData.Get("ShopWorkersIdentity");
			shopWorkersPermission = TestData.Get("ShopWorkersPermission");
			chairLifeCycle = TestData.Get("ChairLifeCycle");
			chairWorkflow = TestData.Get("ChairWorkflow");

			replacementMap.Add("{shopWorkersIdentity}", shopWorkersIdentity);
			replacementMap.Add("{shopWorkersPermission}", shopWorkersPermission);
			replacementMap.Add("{chairLifeCycle}", chairLifeCycle);
			replacementMap.Add("{chairWorkflow}", chairWorkflow);

			replacementMap.Add("{woodTypeDataSource}", woodTypePropertyTestData.DataSource);
			replacementMap.Add("{paintColorDataSource}", paintColorPropertyTestData.DataSource);
			replacementMap.Add("{chairNumberDataSource}", chairNumberPropertyTestData.DataSource);

			SystemActor.AttemptsTo(
				Apply.Aml.FromParameterizedFile(Path.Combine(dataContainer, "S_1_010_Setup.xml"), replacementMap));
		}

		protected override TestDataProvider InitTestDataProvider()
		{
			var languagePostfix = Settings.CultureInfo.ToString().Substring(0, 2);

			var assemblyDir = Path.GetDirectoryName(typeof(TestDataProviderFactory).Assembly.Location);
			var filename = FormattableString.Invariant($"S_1_010_{languagePostfix}.json");
			var folderName = Path.Combine(dataContainer, "Resources");
			var filePath = Path.Combine(assemblyDir, folderName, filename);

			return new TestDataProvider(filePath, Settings.CultureInfo);
		}

		protected override void RunTearDownAmls()
		{
			SystemActor.AttemptsTo(Apply.Aml.FromParameterizedFile(
										Path.Combine(dataContainer, "S_1_010_Cleanup.xml"),
										replacementMap));
		}

		#endregion

		[Test]
		[InnovatorVersionCategory(InnovatorVersion.I14)]

		#region Description

		[Description(@"
			S-1-010 Item Type
				Preconditions:
					a.	Log into Innovator as Admin
					b.	Pin Navigation Panel
				Scenario:
				1.	Create ItemType:
					a.	Select ItemTypes in expanded Administration Tree
					b.	Click the Create New ItemType
					c.	Enter:
						i.	Name: Chair
						ii.	Singular Label: Chair (Chair_椅子)
						iii.	Plural Label: Chairs (Chairs_多くの椅子)
						iv.	Small Icon: Select an Image: Select Innovator tab, Images, and choose any image icon
						v.	Large Icon: Select an Image: Select Innovator tab, Images and choose any image icon
							Ensure that selected images are displayed. Small icon size is 16*16. Large icon size is 64*64.

					d.	In the properties tab click on 'Add Row' button
						i.	Name: wood_type
						ii.	Label: Type of Wood (Type of Wood_木材の種類)
						iii.	Data Type: List
						iv.	Data Source: Type of Wood (Type of Wood_木材の種類) (which we created earlier)

					e.	In the properties tab click on 'Add Row' button
						i.	Name: chair_number
						ii.	Label: Chair Number (Chair Number_チェアナンバー)
						iii.	Data Type: Sequence
						iv.	Data Source: Chair Numbers (Chair Numbers_チェアナンバー)

					f.	In the properties tab click on 'Add Row' button
						i.	Name: paint_color
						ii.	Label: Paint Color (Paint Color_塗装色)
						iii.	Data Type: Color List
						iv.	Data Source: Paint Color (Paint Color_塗装色)

					g.	In the properties tab click on 'Add Row' button
						i.	Name: date_created
						ii.	Label: Date Created (Date Created_作成日)
						iii.	Data Type: Date
						iv.	Pattern: Short Date

					h.	In the properties tab click on 'Add Row' button
						i.	Name: blueprint
						ii.	Label: Blueprint (Blueprint_青写真)
						iii.	Data Type: Item
						iv.	Data Source: File (Type it in)

					i.	Check the Required Check box for: Type of Wood, Paint Color, Date Created

					j.	Select the Life Cycles tab
						i.	Click on 'Select Items' button and add ChairLifeCycleS1010 (ChairLifeCycleS1010_椅子のライフサイクル)

					k.	Select the WorkFlows tab
						i.	Click on 'Select Items' button and add ChairWorkflowS1010 (ChairWorkflowS1010_議長のワークフロー)
						ii.	Check 'Default'

					l.	Select the Can Add tab
						i.	Click on 'Select Items' button and add Shop Workers S1010 (Shop Workers S1010_店員)

					m.	Select the Permissions tab
						i.	Click on 'Select Items' button and add ShopWorkersForIT S1010 (ShopWorkersForIT S1010_私のための店員)
						ii.	Check 'Is Default' check-box

					n.	Click 'Done' and close tab

					o. Search and open created item in ItemTypes Search Grid
						i. Confirm that the item with all added data saved successfully

					p. Close tabs and return to primary Menu TOC

					q.	Open TOC Editor (Administration/Configuration/TOC Editor)
						i.	Click button 'Add ItemType'
						ii.	Select in search grid 'Chair' item type and return it
						iii.	Fill 'Access' field with 'Shop Workers S1010' (Shop Workers S1010_店員)
						iv.	Click 'Save' and close tab

					r.	Open search panel of Chairs item type
						i.Verify column names in Chair grid
						ii. Verify labels in secondary menu

					s. Expand Chairs item type
						i. Verify TOC label is Chairs (Chairs_多くの椅子)

					t.	Close tabs and return to primary Menu TOC
		")]

		#endregion

		public void S_1_010_ItemTypeTest()
		{
			//Preconditions:
			Actor.AttemptsTo(
				Open.NavigationPanel,
				Pin.NavigationPanel
			);

			//Scenario:
			//a,b
			var tocFromUI = NavigationPanelState.TocFromUi;

			Actor.ChecksThat(tocFromUI,
								x =>
								{
									CollectionAssert.Contains(x.Content.Select(node => node.Label).ToList(), administrationLabel,
										"TOC does not contain Node with label '{0}'.", administrationLabel);

									Assert.IsTrue(IsItemTypeInToc(x, administrationLabel, itemTypeLabel),
										"Item Type Label '{0}' does not exist in Node '{1}'.", itemTypeLabel, administrationLabel);
								}
				);

			Actor.AttemptsTo(Create.Item.OfItemType("Administration/ItemType").BySecondaryMenu());

			//c.i - c.iii
			var form = Actor.AsksFor(ItemPageContent.Form);

			Actor.AttemptsTo(
				Set.NewValue(chairItemType.Name).ForProperty("name").OnForm(form),
				Set.NewValue(chairItemType.SingularLabel).ForProperty("label").OnForm(form),
				Set.NewValue(chairItemType.PluralLabel).ForProperty("label_plural").OnForm(form)
			);

			//c.iv - c.v
			Actor.AttemptsTo(
				Set.Image.ForProperty(openIconProperty).OnForm(form).ByIconId(chairItemType.SmallIcon),
				Set.Image.ForProperty(largeIconProperty).OnForm(form).ByIconId(chairItemType.LargeIcon)
			);

			//Ensure that selected images are displayed. Small icon size is 16*16. Large icon size is 64*64.
			Actor.ChecksThat(HtmlAttribute.Of(BaseFormElements.ImageOfField(openIconProperty, form)).Named("src"),
							Does.Contain(chairItemType.SmallIcon));

			Actor.ChecksThat(Size.Of(BaseFormElements.ImageOfField(openIconProperty, form)),
							Is.EqualTo(smallIconSize));

			Actor.ChecksThat(HtmlAttribute.Of(BaseFormElements.ImageOfField(largeIconProperty, form)).Named("src"),
							Does.Contain(chairItemType.LargeIcon));

			Actor.ChecksThat(Size.Of(BaseFormElements.ImageOfField(largeIconProperty, form)),
							Is.EqualTo(largeIconSize));

			//d - i
			foreach (var property in itemProperties)
			{
				Actor.AttemptsTo(Add.Property.ToItemType.With(property));
			}

			relationshipsPanel = Actor.AsksFor(ItemPageContent.RelationshipsPanel);

			//j - m
			foreach (var (tabName, dataItemType, value) in relatedItemData)
			{
				var tabLabel = Actor.AsksFor(LocaleState.LabelOf.RelationshipTab(tabName));

				Actor.AttemptsTo(Select.RelationshipTab.WithName(tabLabel).InRelationshipsPanel(relationshipsPanel));

				var searchDialogColumnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(dataItemType, "name"));

				Actor.AttemptsTo(Create.Relationship.InRelationshipsPanel(relationshipsPanel).
										ViaSelectItems(
											new Dictionary<string, string> { { searchDialogColumnLabel, value } }).
										ByReturnSelected);

				//Set Default checkbox for workflow and IsDefault for permission
				if (tabName.Contains("Workflow") || tabName.Contains("Permission"))
					SetDefaultFor(tabName);
			}

			//n
			Actor.AttemptsTo(
				Save.OpenedItem.ByDoneButton(),
				Close.ActiveItemPage.ByCloseButton
			);

			//o
			Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Administration/ItemType").ByDefaultWay);
			var columnNameLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn("ItemType", "name"));
			Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { columnNameLabel, ItemName } }));
			Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

			foreach (var data in formData)
			{
				Actor.ChecksThat(ItemPageState.FieldValue(data.Key), Is.EqualTo(data.Value));
			}

			var relship = Actor.AsksFor(ItemPageContent.CurrentRelationship);

			var labelColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn(PropertyItemName, "label"));
			foreach (var relationshipProperty in relationshipPropertiesExpectedLabels)
			{
				CheckRelationshipGridValues(relationshipProperty.Key, relship, labelColumnName, relationshipProperty.Value);
			}

			//p
			Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

			//q
			Actor.AttemptsTo(Set.TocAccess.ForItemType(chairItemType.Name)
				.WithParameters(new Dictionary<string, string>() { [accessFieldLabel] = shopWorkersIdentity }));

			//r
			Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath(ItemName).BySecondaryMenu);
			Actor.ChecksThat(MainGridState.Unfrozen.ColumnsNames, Is.EquivalentTo(expectedColumnNames));

			Actor.ChecksThat(TextContent.Of(NavigationPanelElements.CreateNewButton), Is.EqualTo(createNewOption));
			Actor.ChecksThat(TextContent.Of(NavigationPanelElements.SearchButton), Is.EqualTo(searchOption));
			Actor.ChecksThat(TextContent.Of(NavigationPanelElements.Header), Is.EqualTo(chairItemType.PluralLabel));

			//s
			Actor.AttemptsTo(Expand.TocItem(ItemName));
			Actor.ChecksThat(tocFromUI, x => Assert.Contains(chairItemType.PluralLabel, x.Content.Select(node => node.Label).ToList(),
													"TOC does not contain Label '{0}'.", chairItemType.PluralLabel));

			//t
			Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);
		}

		private bool IsItemTypeInToc(Toc toc, string tocNodeName, string itemTypeName)
		{
			var tocItem = toc.Content.FirstOrDefault(node => node.Label.Contains(tocNodeName));
			var relatedItem = tocItem?.Relationships.RelatedItems.FirstOrDefault(it => it.RelatedId.Item.Label == itemTypeName);

			return !(relatedItem is null);
		}

		private void SetDefaultFor(string tabName)
		{
			var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(tabName, "is_default"));

			Actor.AttemptsTo(Set.NewValue(true).
								ForCheckboxInCell(1, columnLabel).
								OfRelationshipGrid(relationshipsPanel));
		}

		private void CheckRelationshipGridValues(string propertyName, ITarget relationship, string columnName, string expectedValue)
		{
			var propertyNameColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn(PropertyItemName, "name"));
			var rowNumber = Actor.AsksFor(RelationshipGridState.Unfrozen.IndexOfRowByValueInColumn(relationship, propertyName, propertyNameColumnName));
			Actor.ChecksThat(RelationshipGridState.Unfrozen.CellValue(relationship, rowNumber, columnName),
																		Is.EqualTo(expectedValue));
		}
	}
}
