using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture, Order(1)]
    public class CreateNoteLibrary : SingleTestBase
    {
        private const string itemTypeName = "d_note";
        private const string NotetextProperty = "_note_text";
        private const string noteNumberProperty = "_note_number";
        private NoteLibrary notelibrary;
        public static string GeneratedNoteNumber;
        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                 TestContext.CurrentContext.TestDirectory,
                 @"DataContainer\TestSamples\NoteLibrary\Resources\notelibrarydata.json");

            string jsonContent = File.ReadAllText(jsonPath);
            notelibrary = Newtonsoft.Json.JsonConvert.DeserializeObject<NoteLibrary>(jsonContent);
        }

        [Test, Order(1)]
        public void CreateNewNoteLibraryTest()
        {
            // 🔹 Use unique part number
            string Notetext = notelibrary.Notetext;           

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open NOte search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_note").BySecondaryMenu);

            // 3. Click New
            Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton(), Wait.UntilDocumentIsLoaded);

            // 4. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);
            Actor.AttemptsTo(Set.NewValue(Notetext).ForProperty(NotetextProperty).OnForm(form));

            // 5. Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // 6. Getting and saving System Generated AMR Number
            var NoteNumber = Actor.AsksFor(ItemPageState.FieldValue(noteNumberProperty)).ToString();
            Console.WriteLine($"Generated Note Number: {NoteNumber}");
            GeneratedNoteNumber = NoteNumber;

            // 7. Close current Item
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

            //8. Get column label dynamically
            var columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn(itemTypeName, "_note_number"));
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { columnLabel, NoteNumber } }));

            // 9. Open created part
            Actor.AttemptsTo(Open.Item.InMainGrid.WithValueInCell(columnLabel, NoteNumber).ByDoubleClick);
        }
    }
}