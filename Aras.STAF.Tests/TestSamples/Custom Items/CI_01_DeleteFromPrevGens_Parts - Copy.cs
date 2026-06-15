using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Locators;
using Aras.TAF.ArasInnovatorBase.Locators.DropdownMenus;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class DeleteFromPrevGens_Parts : SingleTestBase
    {
        private CustomItems CustomItems;
        private string partNumberColumnName;



        protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\CustomItems\Resources\customitemsdata.json");
            string jsonContent = File.ReadAllText(jsonPath);
            CustomItems = Newtonsoft.Json.JsonConvert.DeserializeObject<CustomItems>(jsonContent);
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));


        }
        [Description(@" Test Pre Conditions
			A. Create and save 2 parts
            B. Add one part to the BOM of the other and save the parent
            C. Delete the 2nd part from the BOM and save
            D. Confirm that the former child part cannot be deleted
		")]

        [Test, Order(1)]
        public void DeleteFromPrevGens_PartsTest()
        {

            string partNumber = CustomItems.TestData.ParentPartNumber;
            string PartBom = CustomItems.TestData.ChildPartNumber;

            // Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").ByLoupeIcon);

            // Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, PartBom } }));

            // Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);

            // Click to open the 'More' dropdown menu
            var moreMenu = TAF.ArasInnovator.Locators.ItemPage.ItemCommandBarElements.MoreDropDownOf(commandBar);
            Actor.AttemptsTo(Click.On(moreMenu));


            // Select the option, passing both the parent menu and the label
            Actor.AttemptsTo(Click.On(DropdownSelectElements.OptionOf(moreMenu, "Delete from Prelim Generations")));


            //  Close the item page — returns to the search panel / main grid
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            // Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, PartBom } }));


            //  Delete All Versions via main grid context menu.
            Actor.AttemptsTo(Delete.Item.InMainGrid.WithValueInCell(partNumberColumnName, PartBom).ByContextMenu);
        }

    }
}




