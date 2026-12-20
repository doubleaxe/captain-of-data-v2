using Mafi;
using Mafi.Collections;
using Mafi.Core.Game;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;
using Mafi.Unity.UiToolkit;
using System;
using System.Collections.Generic;

namespace CaptainOfData
{

	public sealed class CaptainOfDataMod : IMod
	{
		private ModManifest manifest;

		public string Name => "CaptainOfData";
		public int Version => 2;
		public bool IsUiOnly => false;
		public Option<IConfig> ModConfig => Option.None;

		public ModManifest Manifest => manifest;
		public ModJsonConfig JsonConfig { get; }

		public CaptainOfDataMod(ModManifest modManifest)
		{
			manifest = modManifest;
			JsonConfig = new ModJsonConfig(this);
		}

		public void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues)
		{
		}

		public void Dispose()
		{
		}

		public void RegisterPrototypes(ProtoRegistrator registrator)
		{
		}

		public void RegisterDependencies(DependencyResolverBuilder depBuilder, ProtosDb protosDb, bool gameWasLoaded)
		{
		}

		public void EarlyInit(DependencyResolver resolver)
		{
		}

		public void Initialize(DependencyResolver resolver, bool gameWasLoaded)
		{
			ApplicationConfig config = ApplicationConfig.FromJsonConfig(JsonConfig);
			Log.Info("CaptainOfDataMod loaded");

			bool hasError = false;
			try
			{
				List<DataExtractor> extractors = new List<DataExtractor>();
				extractors.Add(new VersionDataExtractor(resolver, config));
				extractors.Add(new ProductDataExtractor(resolver, config));
				extractors.Add(new MachineDataExtractor(resolver, config));
				extractors.Add(new FactoryAdvancedDataExtractor(resolver, config));
				extractors.Add(new FactoryAdvancedItemDataExtractor(resolver, config));
				extractors.Add(new ContractDataExtractor(resolver, config));
				extractors.Add(new TransportDataExtractor(resolver, config));
				extractors.Add(new SettlementDataExtractor(resolver, config));
				extractors.Add(new CategoryDataExtractor(resolver, config));

				foreach (DataExtractor extractor in extractors)
				{
					using (extractor)
					{
						try
						{
							extractor.ExtractData();
						}
						catch (Exception e)
						{
							hasError = true;
							Log.Error($"{extractor.GetType().Name}: {e.Message}\n{e.StackTrace}");
						}
					}
				}
			}
			catch (Exception e)
			{
				hasError = true;
				Log.Error($"CaptainOfData export: {e.Message}\n{e.StackTrace}");
			}

			try
			{
				UiRoot uiRoot = resolver.Resolve<UiRoot>();
				uiRoot.Schedule.Execute(() => new ExportDoneDialog(hasError).Open(uiRoot));
			}
			catch (Exception e)
			{
				Log.Error($"CaptainOfData dialog: {e.Message}\n{e.StackTrace}");
			}
		}

	}
}
