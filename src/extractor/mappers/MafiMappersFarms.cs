using Mafi;
using Mafi.Core;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;
using System.Collections.Generic;
using System.Linq;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class PartialProductQuantityData
	{
		public readonly string Id;
		public readonly Fix32 Quantity;

		public PartialProductQuantityData(PartialProductQuantity productQuantity)
		{
			Id = productQuantity.Product.Id.ToString();
			Quantity = productQuantity.Quantity.Value;
		}
	}

	internal class CropData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly ProductQuantityData ProductProduced;
		public readonly Fix32 ConsumedWaterPerDay;
		public readonly Percent ConsumedFertilityPerDay;
		public readonly Percent MinFertilityToStartGrowth;
		public readonly int DaysToGrow;
		public readonly int MonthsToGrow;
		public readonly int? DaysToSurviveWithNoWater;
		public readonly bool RequiresGreenhouse;
		public readonly bool PlantByDefault;
		public readonly bool IsEmptyCrop;

		public CropData(CropProto crop)
		{
			Id = crop.Id.ToString();
			Name = crop.Strings;
			ProductProduced = crop.ProductProduced.IsEmpty ? null : new ProductQuantityData(crop.ProductProduced);
			ConsumedWaterPerDay = crop.ConsumedWaterPerDay.Value;
			ConsumedFertilityPerDay = crop.ConsumedFertilityPerDay;
			MinFertilityToStartGrowth = crop.MinFertilityToStartGrowth;
			DaysToGrow = crop.DaysToGrow;
			MonthsToGrow = crop.MonthsToGrow;
			DaysToSurviveWithNoWater = crop.DaysToSurviveWithNoWater;
			RequiresGreenhouse = crop.RequiresGreenhouse;
			PlantByDefault = crop.PlantByDefault;
			IsEmptyCrop = crop.IsEmptyCrop;
		}
	}

	internal class FertilizerData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly Percent FertilityPerQuantity;
		public readonly Percent MaxFertility;

		public FertilizerData(ProductProto fertilizer, FertilizerProductParam fertilizerParam)
		{
			Id = fertilizer.Id.ToString();
			Name = fertilizer.Strings;
			FertilityPerQuantity = fertilizerParam.FertilityPerQuantity;
			MaxFertility = fertilizerParam.MaxFertility;
		}
	}

	internal class FarmData : MachineData
	{
		public readonly PartialProductQuantityData WaterCollectedPerDay;
		public readonly Percent FertilityReplenishPerDay;
		public readonly Percent YieldMultiplier;
		public readonly Percent DemandsMultiplier;
		public readonly bool HasIrrigationAndFertilizerSupport;
		public readonly bool IsGreenhouse;
		public readonly Fix32 WaterEvaporationPerDay;

		public FarmData(FarmProto farm) : base(farm, farm.TierData, new IRecipeForUi[0])
		{
			WaterCollectedPerDay = new PartialProductQuantityData(farm.WaterCollectedPerDay);
			FertilityReplenishPerDay = farm.FertilityReplenishPerDay;
			YieldMultiplier = farm.YieldMultiplier;
			DemandsMultiplier = farm.DemandsMultiplier;
			HasIrrigationAndFertilizerSupport = farm.HasIrrigationAndFertilizerSupport;
			IsGreenhouse = farm.IsGreenhouse;
			WaterEvaporationPerDay = farm.WaterEvaporationPerDay.Value;
		}
	}

	internal class AnimalFarmData : MachineData
	{
		public readonly string Animal;
		public readonly int AnimalsCapacity;
		public readonly string Carcass;
		public readonly string CarcassOutputPortName;
		public readonly Fix32 AnimalsBornPer100AnimalsPerMonth;
		public readonly Fix32 CarcassMultiplier;
		public readonly PartialProductQuantityData FoodPerAnimalPerMonth;
		public readonly PartialProductQuantityData WaterPerAnimalPerMonth;
		public readonly PartialProductQuantityData ProducedPerAnimalPerMonth;
		public readonly int FoodBufferCapacity;
		public readonly int WaterBufferCapacity;
		public readonly int CarcassBufferCapacity;
		public readonly int ProducedBufferCapacity;

		public AnimalFarmData(AnimalFarmProto farm) : base(farm, farm.TierData, new IRecipeForUi[] { farm.Recipe })
		{
			Animal = farm.Animal.Id.ToString();
			AnimalsCapacity = farm.AnimalsCapacity;
			Carcass = farm.CarcassProto.Id.ToString();
			CarcassOutputPortName = farm.CarcassOutpotPortName.ToString();
			AnimalsBornPer100AnimalsPerMonth = farm.AnimalsBornPer100AnimalsPerMonth;
			CarcassMultiplier = farm.CarcassMultiplier;
			FoodPerAnimalPerMonth = new PartialProductQuantityData(farm.FoodPerAnimalPerMonth);
			WaterPerAnimalPerMonth = new PartialProductQuantityData(farm.WaterPerAnimalPerMonth);
			ProducedPerAnimalPerMonth = farm.ProducedPerAnimalPerMonth.HasValue
				? new PartialProductQuantityData(farm.ProducedPerAnimalPerMonth.Value)
				: null;
			FoodBufferCapacity = farm.FoodBufferCapacity.Value;
			WaterBufferCapacity = farm.WaterBufferCapacity.Value;
			CarcassBufferCapacity = farm.CarcassBufferCapacity.Value;
			ProducedBufferCapacity = farm.ProducedBufferCapacity.Value;
		}
	}
}
