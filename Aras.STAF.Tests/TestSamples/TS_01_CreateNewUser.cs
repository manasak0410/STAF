using Aras.TAF.ArasInnovator12.Actions.Chains.CloseChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.CreateChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.OpenChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.PinChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SaveChains;
using Aras.TAF.ArasInnovator12.Actions.Chains.SetChains;
using Aras.TAF.ArasInnovator12.Locators.Page;
using Aras.TAF.ArasInnovator12.Questions.Contents;
using Aras.TAF.ArasInnovator12.Questions.States;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.AuthorizationChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.DeleteChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.SearchChains;
using Aras.TAF.ArasInnovatorBase.Actions.Chains.UpdateChains;
using Aras.TAF.ArasInnovatorBase.Domain.Attributes;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Aras.TAF.ArasInnovatorBase.Domain.Locale;
using Aras.TAF.ArasInnovatorBase.Models.UserModel;
using Aras.TAF.ArasInnovatorBase.Questions.States.Localization;
using Aras.TAF.Core;
using Aras.TAF.Core.NUnit.Extensions;
using Aras.TAF.Core.Selenium.Actions;
using Aras.TAF.Core.Selenium.Questions;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using BaseWait = Aras.TAF.ArasInnovatorBase.Actions.Chains.WaitChains.Wait;
using Clear = Aras.TAF.ArasInnovatorBase.Actions.Chains.ClearChains.Clear;
using Select = Aras.TAF.ArasInnovatorBase.Actions.Chains.SelectChains.Select;

namespace Aras.STAF.Tests.TestSamples
{
	[TestFixture]
	public class TS_01_CreateNewUser : SingleTestBase
	{
		private const string TestDataFolder = @"DataContainer\TestSamples\TS_01";
		private UserInfo userCarpenter, userWoods;
		private Dictionary<string, string> itemProperties;
		private Dictionary<string, string> actorData;
		private string columnLabel;

		#region Setup and Teardown
		protected override void RunOtherApiPreconditions()
		{
			userWoods = TestData.Get<UserInfo>("JaneUserInfo");
			Actor.ActorInfo.FirstName = userWoods.FirstName;
			Actor.ActorInfo.LastName = userWoods.LastName;
			Actor.AttemptsTo(Update.UserAndIdentityInfo.To(Actor.ActorInfo));
		}

		protected override TestDataProvider InitTestDataProvider()
		{
			return TestDataProviderFactory.GetDataProvider(Path.Combine(TestDataFolder, "Resources"), Settings.CultureInfo);
		}

		protected override void InitTestData()
		{
			userCarpenter = TestData.Get<UserInfo>("JoeUserInfo");
			userCarpenter.DatabaseName = Actor.ActorInfo.DatabaseName;

			itemProperties = new Dictionary<string, string>
			{
				["first_name"] = userCarpenter.FirstName,
				["last_name"] = userCarpenter.LastName,
				["login_name"] = userCarpenter.LoginName,
				["password"] = userCarpenter.Password,
				["confirm_password"] = userCarpenter.Password,
				["logon_enabled"] = "True"
			};

			columnLabel = Actor.AsksFor(LocaleState.LabelOf.GridColumn("User", "login_name"));
			actorData = new Dictionary<string, string> { [columnLabel] = Actor.ActorInfo.LoginName };
		}

		protected override void SetApiPostconditions()
		{
			base.SetApiPostconditions();
			Actor.AttemptsTo(Delete.Item.ViaApi.ByTypeAndProperty("User", "login_name", userCarpenter.LoginName));
			Actor.ActorInfo.FirstName = string.Empty;
			Actor.ActorInfo.LastName = string.Empty;
			Actor.AttemptsTo(Update.UserAndIdentityInfo.To(Actor.ActorInfo));
		}

		#endregion

		[Test]
		[InnovatorVersionCategory(InnovatorVersion.I14_0_6)]
		#region Description
		[Description(@"
			Precondition:
				1. Login to Innovator

			Steps:
				1. Open and Pin navigation panel.
				2. Go to Administration -> Users 
				3. Click the 'Create New User' button
				4. Fill fileds on the form:
					First Name: Joe (Joe_秀夫)
					Last Name: Carpenter (Carpenter_小島)
					Login Name: jcarp (jcarp_小島秀夫)
					Password: jcarp (1)
					Logon Enabled: check
					Click the button in the Manager field, search and double-click on Jane Woods (Jane_謙 Woods_渡辺) for his manager
	
				5. Click 'Done' button
					Verify that First Name, Last Name, Login Name fields are filled correctly, Logon Enabled checkbox is checked
				6. Close Active Item page
				7. Search for Users in Main Grid
					Verify that jcarp user is displayed in Main Grid
				8. Logout from Innovator
				9. Login to the Innovator with jcarp user
					 Confirm that login is successful

				Postcondition:
					1. Logout from Innovator
					2. Delete created user
		")]
		#endregion
		public void TS_01_CreateNewUserTest()
		{
			// 1.Open and Pin navigation panel.
			Actor.AttemptsTo(
				Open.NavigationPanel,
				Pin.NavigationPanel
			);

			// 2.Go to Administration -> Users
			Actor.AttemptsTo(Open.SearchPanel.OfTocItemWithPath("Administration/User").BySecondaryMenu);

			// 3.Click the 'Create New User' button
			Actor.AttemptsTo(Create.Item.OfCurrentItemType.ByNewItemButton());
			Actor.AttemptsTo(Wait.UntilDocumentIsLoaded);
			var currentRelationship = Actor.AsksFor(ItemPageContent.CurrentRelationship);
			Actor.AttemptsTo(BaseWait.ForRelationshipOpening(currentRelationship));

			// 4.Fill fileds on the form
			var userForm = Actor.AsksFor(ItemPageContent.Form);

			foreach (var property in itemProperties)
			{
				Actor.AttemptsTo(Set.NewValue(property.Value).ForProperty(property.Key).OnForm(userForm));
			}

			Actor.AttemptsTo(Set.ItemWithData(actorData).ForProperty("manager").OnForm(userForm).ByButton.AndDoubleClick);

			// 5.Click 'Select image' link, select image 'Activity2.svg'
			Actor.AttemptsTo(Open.Dialog.Image.FromForm(userForm).ForProperty("picture"));
			var dialogContainer = Actor.AsksFor(ItemPageContent.DialogsContainer);
			Actor.AttemptsTo(Select.InnovatorIcon.InImageDialog(dialogContainer).ById("Action.svg"));

			// 6.Click 'Done' button
			Actor.AttemptsTo(Save.OpenedItem.ByDoneButton());

			// Verify that First Name, Last Name, Login Name fields are filled correctly, Logon Enabled checkbox is checked
			itemProperties.Remove("password");
			itemProperties.Remove("confirm_password");
			itemProperties["manager"] = userWoods.FirstName + " " + userWoods.LastName;

			foreach (var property in itemProperties)
			{
				Actor.ChecksThat(ItemPageState.FieldValue(property.Key),
					a => Assert.That(a.ToString(), Is.EqualTo(property.Value)));
			}

			// 7.Close Active Item page
			Actor.AttemptsTo(Close.ActiveItemPage.ByCloseButton);

			// 8.Search for Users in Main Grid
			Actor.AttemptsTo(
				Clear.SearchCriteria.InMainGrid,
				Search.Simple.InMainGrid.With(new Dictionary<string, string> { [columnLabel] = userCarpenter.LoginName })
			);

			// Verify that jcarp user is displayed in Main Grid
			Actor.ChecksThat(MainGridState.VisibleRowsCount, Is.EqualTo(1));

			// 9.Logout from Innovator
			Actor.AttemptsTo(LogOut.FromInnovator);

			// 10.Login to the Innovator with jcarp user
			Actor.AttemptsTo(LogIn.ToInnovator.As(userCarpenter));
			Actor.AttemptsTo(Wait.UntilDocumentIsLoaded);

			// 11.Confirm that login is successful
			Actor.ChecksThat(Displayed.Of(PageElements.Header), Is.True);
		}
	}
}
