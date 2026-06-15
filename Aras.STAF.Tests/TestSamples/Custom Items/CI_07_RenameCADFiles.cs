using Aras.STAF.Tests.Models;
using Aras.TAF.ArasInnovator.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Locators.ItemPage;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovatorBase;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.DisableChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.UploadChains;
using Aras.TAF.ArasInnovatorBase.Locators;
using Aras.TAF.ArasInnovatorBase.Locators.DropdownMenus;
using Aras.TAF.ArasInnovatorBase.Locators.ItemPage;
using Aras.TAF.ArasInnovatorBase.Questions.States;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.Selenium.Actions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;

namespace Aras.STAF.Tests.TestSamples
{
    [TestFixture]
    public class RenameCADFiles : SingleTestBase
    {
        private CustomItems CustomItems;
        private string CADDocumentNumberColumnName;     

         protected override void InitTestData()
        {

            string jsonPath = Path.Combine(
              TestContext.CurrentContext.TestDirectory,
              @"DataContainer\TestSamples\CustomItems\Resources\customitemsdata.json");
            string jsonContent = File.ReadAllText(jsonPath);
            CustomItems = Newtonsoft.Json.JsonConvert.DeserializeObject<CustomItems>(jsonContent);
            CADDocumentNumberColumnName = Actor.AsksFor(LocaleState.LabelOf.GridColumn("CAD", "item_number"));
            
        }        

        [Test]
        public void RenameCADFilesTest()
        {

            string CADDocumentNumber = CustomItems.TestData.CADNumber;
            string attachedFileName = CustomItems.TestData.filepath.Replace("C:\\Users\\manasak.SG\\Downloads\\", "").Trim();
           
            string filePath = CustomItems.TestData.filepath;
          
            // Open and Pin navigation panel.
            Actor.AttemptsTo(Open.NavigationPanel, Pin.NavigationPanel);

            // Go to Design -> Parts
            Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Design/CAD").ByLoupeIcon);

            // Search for 'Part', open it
           Actor.AttemptsTo(Search.Simple.InMainGrid.With(new Dictionary<string, string> { { CADDocumentNumberColumnName, CADDocumentNumber } }));

           // Click 'Edit' button
            Actor.AttemptsTo(Open.Item.InMainGrid.WithRowNumber(1).ForEdit);

            var form = Actor.AsksFor(ItemPageContent.Form);
            
            //  Disable the native file window so it doesn't hang the browser
            Actor.AttemptsTo(Disable.UploadWindowPopUp);

            Actor.AttemptsTo(Open.Dialog.File.FromForm(form).ForProperty("native_file"));
            
            //Uploads file             
            Actor.AttemptsTo(Upload.File.ViaInput(filePath));                

            // Save  current Item
            Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

            // Assertion of attached file name
            Actor.ChecksThat(ItemPageState.FieldValue("native_file"), value => Assert.That(value, Is.EqualTo(attachedFileName)));
            Console.WriteLine("Attached File Name : " + attachedFileName);

            var commandBar = Actor.AsksFor(TAF.ArasInnovator.Questions.Contents.ItemPageContent.CommandBar);

            // Click to open the 'More' dropdown menu
            var moreMenu = TAF.ArasInnovator.Locators.ItemPage.ItemCommandBarElements.MoreDropDownOf(commandBar);
            Actor.AttemptsTo(Click.On(moreMenu));

            // Select the option, passing both the parent menu and the label
            Actor.AttemptsTo(Click.On(DropdownSelectElements.OptionOf(moreMenu, "Rename CAD Files")));

            string fileName = Path.GetFileNameWithoutExtension(attachedFileName);
            string extension = Path.GetExtension(attachedFileName);
            Console.WriteLine("File Name After Renaming :" + CADDocumentNumber + extension);

          // Assertion of FileName After Renaming
          Actor.ChecksThat(ItemPageState.FieldValue("native_file"), value => Assert.That(value, Is.EqualTo(CADDocumentNumber + extension)));

            //Close Current Item Page
            Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);
        }

    }
}


