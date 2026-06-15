using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(2)]
    public class EditAircraft : SingleTestBase
    {
        private string ShipnumberColumnName;       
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

        [Test, Order(2)]
        public void AircraftEditTest()
        {
            // 🔹 Use unique part number
            string ShipNumber = aircraftdata.ShipNumber;
            string RegistrationNumberEdited = "3000001";
            string ManufacturerSerialNumber = "100008";          
            ShipnumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_aircraft", "_ship_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Part search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_aircraft").BySecondaryMenu);

            // 3.Search for 'Part001', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ShipnumberColumnName, ShipNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);

            Actor.AttemptsTo(Set.NewValue(RegistrationNumberEdited).ForProperty(registartionNumber).OnForm(form));
            Actor.AttemptsTo(Set.NewValue(ManufacturerSerialNumber).ForProperty(manufacturer_Serial_Number).OnForm(form));

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // Search for part in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { ShipnumberColumnName, ShipNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, BaseWait.UntilDocumentIsLoaded);

            // Assertion of changes
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(registartionNumber), Is.EqualTo(RegistrationNumberEdited));
            Actor.ChecksThat(TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(manufacturer_Serial_Number), Is.EqualTo(ManufacturerSerialNumber));

        }
    }
}