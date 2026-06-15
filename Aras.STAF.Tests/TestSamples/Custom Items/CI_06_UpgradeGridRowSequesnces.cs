using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SelectChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Models.LocaleModels;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using Aras.TAF.Core.Selenium.Actions.CloseActions.Alert;
using Aras.TAF.Core.Selenium.Actions.SetActions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using static Aras.TAF.ArasInnovatorBase.Domain.Locale.LocaleKeys.Innovator;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;
using Close = Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains.Close;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class UpgradeGridRowSequesnces : SingleTestBase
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
       
        [Test, Order(2)]
        public void UpgradeGridRowSequesncesTest()
        {
            // 🔹 Use unique part number
            string partNumber = CustomItems.TestData.PartNumberToUpgradeSequence;
           

            partNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("Part", "item_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Part search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/Part").BySecondaryMenu);

            // 3.Search for 'Part', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { partNumberColumnName, partNumber } }));


            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            var relationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
            Actor.AttemptsTo(TAF.ArasInnovator.Actions.Chains.SelectChains.Select.Item.InRelationshipGrid(relationship).WithRowNumber(1));
            Actor.AttemptsTo(OpenContextMenu.InCurrentLocation);

            // open Actions from context menu           
           Actor.AttemptsTo(TAF.ArasInnovator.Actions.Chains.SelectChains.Select.ContextMenuOption("Actions").OnRelationshipGridRow(1).OfRelationshipsGrid(relationship));

            //Actor.AttemptsTo(TAF.ArasInnovator.Actions.Chains.SelectChains.Select.ContextMenuOption("Upgrade Grid Row Sequence").OnRelationshipGridRow(1).OfRelationshipsGrid(relationship));

            Actor.AttemptsTo(Wait.UntilAlertWillAppear);


            // enter value into prompt textbox
            Actor.AttemptsTo(new SetValueInPrompt("2"));

            // accept alert
            Actor.AttemptsTo(new CloseAlertByAccept());

            Actor.AttemptsTo(new SetValueInPrompt("1"));
            Actor.AttemptsTo(new CloseAlertByAccept());
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);
        }
    }
}