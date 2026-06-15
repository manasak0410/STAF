using NUnit.Framework;

namespace Aras.STAF.Tests
{
	/// <summary>
	/// Class for storing services required to be implemented once as soon as test run is finished
	/// </summary>
	[SetUpFixture]
	public class OneTimeTearDown
	{
		/// <summary>
		/// Method for containing list of services required to be implemented once as soon as test run is finished
		/// </summary>
		[OneTimeTearDown]
		public static void GlobalTearDown()
		{
		}
	}
}

