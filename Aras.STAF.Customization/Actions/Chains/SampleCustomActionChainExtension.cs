namespace Aras.STAF.Customization.Actions.Chains
{
	///// <summary>
	///// Extension methods for the <see cref="CloseSomethingWithTitle"/> from SampleCustomActionChain.cs
	///// </summary>
	public static class SampleCustomActionChainExtension
	{
		//public static SampleCustomActionChainExtensionExample ByShortcut(
		//	this CloseSomethingWithTitleChain closeWithTitleChain, string shortcut)
		//{
		//	Guard.ForNull(closeWithTitleChain, nameof(closeWithTitleChain));

		//	return Ioc.Container.GetWithParameter<CloseSomethingWithTitleByShortcut>(
		//		(key: nameof(closeWithTitleChain), value: closeWithTitleChain),
		//		(key: nameof(shortcut), value: shortcut));
		//}
	}

	// Sample of usage:
	// after adding this extension you gain an opportunity not only to:
	//	Close.Something.WithTitle(title);
	// but also:
	// Close.Something.WithTitle(title).ByShortcut(shortcut);
}
