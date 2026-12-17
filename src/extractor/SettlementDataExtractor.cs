using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Settlements;
using Mafi.Core.Population.Edicts;
using System;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class SettlementDataExtractor : DataExtractor
	{
		public SettlementDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "settlement")
		{
		}

		public override void ExtractData()
		{
			_jsonWriter.WriteStartObject();

			WriteSection("settlement_module", _protosDb.All<SettlementModuleProto>(), ExtractSettlementModule);
			WriteSection("settlement_clinic", _protosDb.All<HospitalProto>(), ExtractClinic);
			WriteSection("edict", _protosDb.All<EdictProto>(), ExtractEdict);
			WriteSection("housing", _protosDb.All<SettlementHousingModuleProto>(), ExtractHousing);

			_jsonWriter.WriteEndObject();
		}

		private void WriteSection<T>(string key, IEnumerable<T> enumerable, Action<T> extractor)
		{
			_jsonWriter.WritePropertyName(key);
			_jsonWriter.WriteStartArray();
			foreach (T obj in enumerable)
			{
				extractor(obj);
			}
			_jsonWriter.WriteEndArray();
		}

		private void ExtractSettlementModule(SettlementModuleProto module)
		{
			ExtractImage(module.Id.ToString(), module.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new SettlementModuleData(module));
		}

		private void ExtractClinic(HospitalProto clinic)
		{
			ExtractImage(clinic.Id.ToString(), clinic.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new ClinicData(clinic));
		}

		private void ExtractEdict(EdictProto edict)
		{
			ExtractImage(edict.Id.ToString(), edict.IconPath);
			if (edict is EdictWithPropertiesProto withProperties)
			{
				_jsonSerializer.Serialize(_jsonWriter, new EdictWithPropertiesData(withProperties));
			}
			else if (edict is FoodConsumptionEdictProto food)
			{
				_jsonSerializer.Serialize(_jsonWriter, new FoodConsumptionEdictData(food));
			}
			else if (edict is PopsBoostEdictProto popBoost)
			{
				_jsonSerializer.Serialize(_jsonWriter, new PopsBoostEdictData(popBoost));
			}
			else if (edict is PopsEvictionEdictProto eviction)
			{
				_jsonSerializer.Serialize(_jsonWriter, new PopsEvictionEdictData(eviction));
			}
			else if (edict is PopsQuarantineEdictProto quarantine)
			{
				_jsonSerializer.Serialize(_jsonWriter, new PopsQuarantineEdictData(quarantine));
			}
			else
			{
				_jsonSerializer.Serialize(_jsonWriter, new EdictData(edict));
			}
		}

		private void ExtractHousing(SettlementHousingModuleProto housing)
		{
			ExtractImage(housing.Id.ToString(), housing.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new HousingData(housing));
		}
	}
}
