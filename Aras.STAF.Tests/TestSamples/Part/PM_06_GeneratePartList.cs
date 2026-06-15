using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Locators.Page;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Locators;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using Aras.TAF.Core.Selenium.Actions.Clicks;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(6)]
    public class GeneratePartList : SingleTestBase
    {
        private string partNumberColumnName;
        private PartInfo partInfo;

        private const string itemNumberProperty = "item_number";
        protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\Part\Resources\partinfo.json");
            string jsonContent = File.ReadAllText(jsonPath);
            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));           
        }


        [Test, Order(6)]
        public void GeneratePartListTest()
        {
            // 🔹 Use unique part number
            string partNumber = partInfo.PartNumber; 
            
            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", itemNumberProperty));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Part search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").BySecondaryMenu);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView);

            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);
            
            // 1. Click to open the 'More' dropdown menu
            var moreMenu = ItemCommandBarElements.MoreDropDownOf(commandBar);
            Actor.AttemptsTo(Click.On(moreMenu));

            // 2. Select the option, passing both the parent menu and the label
            Actor.AttemptsTo(Click.On(DropdownSelectElements.OptionOf(moreMenu, "Generate Parts List")));

            //Check for pdf value 
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue("_parts_list"), Is.EqualTo(partNumber + "-PL.pdf"));
            Console.WriteLine("Generated File Name :" + partNumber + "-PL.pdf");

            // Save and close the item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

        }
    }
}