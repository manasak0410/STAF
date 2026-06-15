using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovator12.Questions.States;

using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture]
    [Order(1)]
    public class PartComplete : GroupingTestBase
    {
        private const string itemTypeName = "Part";
        private const string itemNumberProperty = "item_number";
        private const string nameProperty = "name";
        private const string dueDateProperty = "_due_date";

        private PartInfo partInfo;

        private static string createdPartNumber;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\Part\Resources\partinfo.json");

            string jsonContent = File.ReadAllText(jsonPath);

            partInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<PartInfo>(jsonContent);
        }

        [Test]
        [Order(1)]
        public void CreatePartTest()
        {
            string partNumber = partInfo.PartNumber;
            string partName = partInfo.PartName;
            string dueDate = partInfo.DueDate;

            // Open Navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // Open Part Search
            Actor.AttemptsTo(
                Open.SearchPanel.OfTocItemWithPath("Design/Part").BySecondaryMenu);

            // Create New Part
            Actor.AttemptsTo(
                Create.Item.OfCurrentItemType.ByNewItemButton(),
                Wait.UntilDocumentIsLoaded);

            // Fill Form
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(
                Set.NewValue(partNumber).ForProperty(itemNumberProperty).OnForm(form));

            Actor.AttemptsTo(
                Set.NewValue(partName).ForProperty(nameProperty).OnForm(form));

            Actor.AttemptsTo(
                Set.NewValue(dueDate).ForProperty(dueDateProperty).OnForm(form));

            // Save Part
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Store Part Number for next test
            createdPartNumber = Actor
                .AsksFor(ItemPageState.FieldValue(itemNumberProperty))
                .ToString();

            Console.WriteLine($"Created Part Number: {createdPartNumber}");

            // Close Item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);
        }

        [Test]
        [Order(2)]
        public void EditPartTest()
        {
            string updatedPartName = partInfo.PartName + "_Edited";

            // Get Grid Column Label
            var columnLabel = Actor.AsksFor(
                LocaleState.LabelOf.GridColumn(itemTypeName, itemNumberProperty));

            // Search Created Part
            Actor.AttemptsTo(
                Search.Simple.InMainGrid.With(
                    new System.Collections.Generic.Dictionary<string, string>
                    {
                        { columnLabel, createdPartNumber }
                    }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // Edit Name
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(
                Set.NewValue(updatedPartName)
                    .ForProperty(nameProperty)
                    .OnForm(form));

            // Save Changes
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            Console.WriteLine("Part Edited Successfully");

            // Close Item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);
        }
    }
}