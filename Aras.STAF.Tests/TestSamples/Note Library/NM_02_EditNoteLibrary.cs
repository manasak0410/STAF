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
    public class EditNoteLibrary : SingleTestBase
    {
        private string noteNumberColumnName;
       
        private const string NoteNumberProperty = "_note_number";
        private const string NoteTextProperty = "_note_text";
        private NoteLibrary notelibrary;

        protected override void InitTestData()
        {
            string jsonPath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                @"DataContainer\TestSamples\NoteLibrary\Resources\notelibrarydata.json");


            string jsonContent = File.ReadAllText(jsonPath);
            notelibrary = Newtonsoft.Json.JsonConvert.DeserializeObject<NoteLibrary>(jsonContent);
        }

        [Test, Order(2)]
        public void NoteLibraryEditTest()
        {
            // 🔹 Use unique part number
            string noteNumber = CreateNoteLibrary.GeneratedNoteNumber;
            string noteText = "NOTE TEXT EDITED";
            noteNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("d_note", "_note_number"));

            // 1. Open navigation
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // 2. Open Note  search
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/d_note").BySecondaryMenu);

            // 3.Search for 'Note', open it
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { noteNumberColumnName, noteNumber } }));

            // 4.Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            // 5. Fill form
            var form = Actor.AsksFor(ItemPageContent.Form);                 
            Actor.AttemptsTo(Set.NewValue(noteText).ForProperty(NoteTextProperty).OnForm(form));

            // Save
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton(), Close.ActiveItemPage.ByCloseButton);

            // Search for Note in Main Grid
            Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { noteNumberColumnName, noteNumber } }));
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForView, BaseWait.UntilDocumentIsLoaded);

            // Assertion of changes     
             Actor.ChecksThat(
             TAF.ArasInnovator12.Questions.States.ItemPageState.FieldValue(NoteTextProperty), Is.EqualTo(noteText));
        }
    }
}