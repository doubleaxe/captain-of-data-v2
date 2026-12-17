using Mafi;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.Buildings.Settlements;
using Mafi.Core.Population;
using Mafi.Core.Population.Edicts;
using Mafi.Core.Products;
using Mafi.Core.PropertiesDb;
using Mafi.Core.Prototypes;
using System.Collections.Generic;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class NeedIncreaseData
	{
		public readonly string Need;
		public readonly Percent Increase;

		public NeedIncreaseData(PopNeedProto need, Percent increase)
		{
			Need = need.Id.ToString();
			Increase = increase;
		}
	}

	internal class UnityIncreaseData
	{
		public readonly string[] Needs;
		public readonly Percent Increase;

		public UnityIncreaseData(ImmutableArray<PopNeedProto> needs, Percent increase)
		{
			List<string> needIds = new List<string>();
			foreach (PopNeedProto need in needs)
			{
				needIds.Add(need.Id.ToString());
			}
			Needs = needIds.ToArray();
			Increase = increase;
		}
	}

	internal class SettlementModuleData : MachineData
	{
		public readonly string PopsNeed;
		public readonly string InputProduct;
		public readonly string OutputProduct;
		public readonly Fix32 ConsumedPerPopPerMonth;
		public readonly Fix32 ProducedPerPopPerMonth;
		public readonly int InputBufferCapacity;
		public readonly int OutputBufferCapacity;
		public readonly int? EmissionIntensity;
		public readonly bool StayConnectedToLogisticsByDefault;
		public readonly bool AnimateOnlyWhenServicingPops;

		public SettlementModuleData(SettlementModuleProto module) : base(module, null, null)
		{
			PopsNeed = module.PopsNeed.Id.ToString();
			InputProduct = module.InputProduct.Id.ToString();
			OutputProduct = module.OutputProduct.ValueOrNull?.Id.ToString();
			ConsumedPerPopPerMonth = module.GetConsumedPerPopPerMonth(1, Percent.Hundred).Value;
			ProducedPerPopPerMonth = module.OutputProduct.HasValue ? module.GetProducedPerPopPerMonth(1, Percent.Hundred).Value : default(Fix32);
			InputBufferCapacity = module.InputBufferCapacity.Value;
			OutputBufferCapacity = module.OutputBufferCapacity.Value;
			ElectricityConsumed = module.ElectricityConsumed.Value;
			EmissionIntensity = module.EmissionIntensity;
			StayConnectedToLogisticsByDefault = module.StayConnectedToLogisticsByDefault;
			AnimateOnlyWhenServicingPops = module.AnimateOnlyWhenServicingPops;
		}
	}

	internal class MedicalSuppliesData
	{
		public readonly string Product;
		public readonly Fix32 UpointsWhenProvided;
		public readonly Percent HealthPointsWhenProvided;
		public readonly Percent MortalityDeductionWhenProvided;

		public MedicalSuppliesData(ProductProto product, MedicalSuppliesParam param)
		{
			Product = product.Id.ToString();
			UpointsWhenProvided = param.GetUnityWhenProvided(Percent.Hundred).Value;
			HealthPointsWhenProvided = param.HealthPointsWhenProvided;
			MortalityDeductionWhenProvided = param.MortalityDeductionWhenProvided;
		}
	}

	internal class ClinicData : MachineData
	{
		public readonly string PopsNeed;
		public readonly int BuffersCount;
		public readonly int CapacityPerBuffer;
		public readonly Fix32 SuppliesConsumedPerHundredPopsPerMonth;
		public readonly int? EmissionIntensity;
		public readonly MedicalSuppliesData[] Supplies;

		public ClinicData(HospitalProto clinic) : base(clinic, clinic.TierData, null)
		{
			PopsNeed = clinic.PopsNeed.Id.ToString();
			ElectricityConsumed = clinic.PowerRequired.Value;
			BuffersCount = clinic.BuffersCount;
			CapacityPerBuffer = clinic.CapacityPerBuffer.Value;
			SuppliesConsumedPerHundredPopsPerMonth = clinic.GetSuppliesConsumedQuantityFromPopDays(3000, Percent.Hundred).Value;
			EmissionIntensity = clinic.EmissionIntensity;

			List<MedicalSuppliesData> supplies = new List<MedicalSuppliesData>();
			foreach (ProductProto product in clinic.SupportedProducts)
			{
				MedicalSuppliesParam param = product.GetParam<MedicalSuppliesParam>().ValueOrNull;
				if (param != null)
				{
					supplies.Add(new MedicalSuppliesData(product, param));
				}
			}
			Supplies = supplies.ToArray();
		}
	}

	internal class HousingData : MachineData
	{
		public readonly int Capacity;
		public readonly Fix32 UpointsCapacity;
		public readonly NeedIncreaseData[] NeedsIncreases;
		public readonly UnityIncreaseData[] UnityIncreases;

		public HousingData(SettlementHousingModuleProto housing) : base(housing, housing.TierData, null)
		{
			Capacity = housing.Capacity;
			UpointsCapacity = housing.UpointsCapacity.Value;

			List<NeedIncreaseData> needIncreases = new List<NeedIncreaseData>();
			foreach (KeyValuePair<PopNeedProto, Percent> pair in housing.NeedsIncreases)
			{
				needIncreases.Add(new NeedIncreaseData(pair.Key, pair.Value));
			}
			NeedsIncreases = needIncreases.ToArray();

			List<UnityIncreaseData> unityIncreases = new List<UnityIncreaseData>();
			foreach (KeyValuePair<ImmutableArray<PopNeedProto>, Percent> pair in housing.UnityIncreases)
			{
				unityIncreases.Add(new UnityIncreaseData(pair.Key, pair.Value));
			}
			UnityIncreases = unityIncreases.ToArray();
		}
	}

	internal class PropertyChangeData
	{
		public readonly string Property;
		public readonly Percent Value;

		public PropertyChangeData(PropertyId<Percent> property, Percent value)
		{
			Property = property.ToString();
			Value = value;
		}
	}

	internal class EdictData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly string Category;
		public readonly Fix32 MonthlyUpointsCost;
		public readonly bool IsGeneratingUnity;
		public readonly bool IsAdvanced;
		public readonly string PreviousTier;
		public readonly string NextTier;
		public readonly string Type;

		public EdictData(EdictProto edict)
		{
			Id = edict.Id.ToString();
			Name = edict.Strings;
			Category = edict.Category.Id.ToString();
			MonthlyUpointsCost = edict.MonthlyUpointsCost.Value;
			IsGeneratingUnity = edict.IsGeneratingUnity;
			IsAdvanced = edict.IsAdvanced;
			PreviousTier = edict.PreviousTier.ValueOrNull?.Id.ToString();
			NextTier = edict.NextTier.ValueOrNull?.Id.ToString();
			Type = edict.GetType().Name;
		}
	}

	internal class FoodConsumptionEdictData : EdictData
	{
		public readonly Percent ConsumptionDiff;

		public FoodConsumptionEdictData(FoodConsumptionEdictProto edict) : base(edict)
		{
			ConsumptionDiff = edict.ConsumptionDiff;
		}
	}

	internal class PopsBoostEdictData : EdictData
	{
		public readonly Percent PopsGrowthBoost;

		public PopsBoostEdictData(PopsBoostEdictProto edict) : base(edict)
		{
			PopsGrowthBoost = edict.PopsGrowthBoost;
		}
	}

	internal class PopsEvictionEdictData : EdictData
	{
		public readonly Percent MonthlyPopsEvictionRate;

		public PopsEvictionEdictData(PopsEvictionEdictProto edict) : base(edict)
		{
			MonthlyPopsEvictionRate = edict.MonthlyPopsEvictionRate;
		}
	}

	internal class PopsQuarantineEdictData : EdictData
	{
		public readonly Percent DiseaseReduction;
		public readonly Percent WorkersToWithhold;

		public PopsQuarantineEdictData(PopsQuarantineEdictProto edict) : base(edict)
		{
			DiseaseReduction = edict.DiseaseReduction;
			WorkersToWithhold = edict.WorkersToWithhold;
		}
	}

	internal class EdictWithPropertiesData : EdictData
	{
		public readonly string PropertyGroup;
		public readonly PropertyChangeData[] PropertiesToApply;

		public EdictWithPropertiesData(EdictWithPropertiesProto edict) : base(edict)
		{
			PropertyGroup = edict.PropertyGroup;
			List<PropertyChangeData> properties = new List<PropertyChangeData>();
			foreach (KeyValuePair<PropertyId<Percent>, Percent> pair in edict.PropertiesToApply)
			{
				properties.Add(new PropertyChangeData(pair.Key, pair.Value));
			}
			PropertiesToApply = properties.ToArray();
		}
	}
}
