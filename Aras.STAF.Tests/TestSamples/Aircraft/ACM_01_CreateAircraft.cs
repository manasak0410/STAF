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
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreateAircraftTest : SingleTestBase
    {
        private  string itemTypeName;
        private const string shipNumberProperty = "_ship_number";
        private const string manufacturer_Serial_Number = "_msn";
        private const string registartionNumber = "_registration_number";
        private Aircraft aircraftdata;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\Aircraft\Resources\aircraftdata.json");

            string jsonContent = File.ReadAllText(jsonPath);

            aircraftdata = Newtonsoft.Json.JsonConvert.DeserializeObject<Aircraft>(jsonContent);
        }


        [Test, Order(1)]
        public void CreateNewAircraft()
        {
            // 🔹 Use unique part number
            string ShipNumber = aircraftdata.ShipNumber;
            string ManufacturerSerialNumber = aircraftdata.ManufacturerSerialNumber;
            string RegistrationNumber = aircraftdata.RegistrationNumber;
            itemTypeName = aircraftdata.itemTypeName;
            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Aircraft search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_aircraft").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(),Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(Set.NewValue(ShipNumber).ForProperty(shipNumberProperty).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(ManufacturerSerialNumber).ForProperty(manufacturer_Serial_Number).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(RegistrationNumber).ForProperty(registartionNumber).OnForm(form));

            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // 6. Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, shipNumberProperty));
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { columnLabel, ShipNumber } }));

            // 7. Open created part
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, ShipNumber).ByDoubleClick);
        }
    }
}