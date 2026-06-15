using Aras.TAF.ArasInnovator.Services.DI;
using Aras.TAF.ArasInnovatorBase.Domain.Enums;
using Aras.TAF.ArasInnovatorBase.Domain.Interfaces;
using Aras.TAF.ArasInnovatorBase.Extensions;
using Aras.TAF.Core.Extensions;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aras.STAF.Tests.DI
{
	/// <summary>
	/// Allows to configure content of global IoC-container (composition root for IoC-container)
	/// </summary>
	public class InnovatorTestsCompositionRoot : Innovator14PlusCompositionRoot
	{
		protected Dictionary<InnovatorVersion, INinjectModule> InnovatorVersionForTestsModulesMap { get; set; }
		//protected Dictionary<ComponentEngineeringVersion?, INinjectModule> CeReleaseVersionModulesMap { get; set; }
		//protected Dictionary<TechnicalDocumentationVersion?, INinjectModule> TdReleaseVersionModulesMap { get; set; }
		//protected Dictionary<ProgramManagementVersion?, INinjectModule> PmReleaseVersionModulesMap { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="InnovatorTestsCompositionRoot"/> class
		/// </summary>
		/// <param name="settings">IoC settings</param>
		public InnovatorTestsCompositionRoot(IIocSettings settings) : base(settings)
		{
			InnovatorVersionForTestsModulesMap =
				new Dictionary<InnovatorVersion, INinjectModule>
				{
					[InnovatorVersion.I14_0_6] = new Innovator14_0_6_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_7] = new Innovator14_0_7_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_8] = new Innovator14_0_8_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_9] = new Innovator14_0_9_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_10] = new Innovator14_0_10_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_11] = new Innovator14_0_11_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_12] = new Innovator14_0_12_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_13] = new Innovator14_0_13_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_14] = new Innovator14_0_14_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_15] = new Innovator14_0_15_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_16] = new Innovator14_0_16_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_17] = new Innovator14_0_17_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_18] = new Innovator14_0_18_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_19] = new Innovator14_0_19_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_20] = new Innovator14_0_20_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_21] = new Innovator14_0_21_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_22] = new Innovator14_0_22_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_23] = new Innovator14_0_23_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_24] = new Innovator14_0_24_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_25] = new Innovator14_0_25_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_26] = new Innovator14_0_26_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_27] = new Innovator14_0_27_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_0_28] = new Innovator14_0_28_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_29_0] = new Innovator14_29_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_30_0] = new Innovator14_30_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_31_0] = new Innovator14_31_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_32_0] = new Innovator14_32_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_33_0] = new Innovator14_33_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_34_0] = new Innovator14_34_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_35_0] = new Innovator14_35_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_36_0] = new Innovator14_36_0_TestsDefaultConfiguration(),
					[InnovatorVersion.I14_37_0] = new Innovator14_37_0_TestsDefaultConfiguration()
				};

			//CeReleaseVersionModulesMap =
			//	new Dictionary<ComponentEngineeringVersion?, INinjectModule>
			//	{
			//		[ComponentEngineeringVersion.I14_0_1] = new CustomCE14_0_1_DefaultConfiguration()
			//	};

			//TdReleaseVersionModulesMap =
			//	new Dictionary<TechnicalDocumentationVersion?, INinjectModule>
			//	{
			//		[TechnicalDocumentationVersion.I14_0_1] = new CustomTD14_0_1_DefaultConfiguration()
			//	};

			//PmReleaseVersionModulesMap =
			//	new Dictionary<ProgramManagementVersion?, INinjectModule>
			//	{
			//		[ProgramManagementVersion.I14_0_1] = new CustomPM14_0_1_DefaultConfiguration()
			//	};
		}

		/// <inheritdoc />
		public override INinjectModule[] GetModules()
		{
			var defaultModules = base.GetModules().ToList();
			defaultModules.Add(InnovatorVersionForTestsModulesMap[GetSuitableInnovatorVersion()]);

			//if (Settings.ApplicationsSettings?.CE != null)
			//{
			//	defaultModules.Add(CeReleaseVersionModulesMap[Settings.ApplicationsSettings.CE]);
			//}

			//if (Settings.ApplicationsSettings?.TechDoc != null)
			//{
			//	defaultModules.Add(TdReleaseVersionModulesMap[Settings.ApplicationsSettings.TechDoc]);
			//}

			//if (Settings.ApplicationsSettings?.PM != null)
			//{
			//	defaultModules.Add(PmReleaseVersionModulesMap[Settings.ApplicationsSettings.PM]);
			//}

			return defaultModules.ToArray();
		}

		internal InnovatorVersion GetSuitableInnovatorVersion()
		{
			var versions = Settings.InnovatorVersion.GetSortedInnovatorVersionsList();

			foreach (var version in versions)
			{
				if (InnovatorVersionForTestsModulesMap.ContainsKey(version))
				{
					return version;
				}
			}

			throw new NotSupportedException(
				FormattableString.Invariant(
					$"'Innovator {Settings.InnovatorVersion.GetDescription()}' is not supported. Minimal supported version is '{InnovatorVersionForTestsModulesMap.Keys.Min().GetDescription()}'."));
		}
	}
}