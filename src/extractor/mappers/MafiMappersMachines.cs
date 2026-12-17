using Mafi;
using Mafi.Base.Prototypes.Machines;
using Mafi.Base.Prototypes.Machines.PowerGenerators;
using Mafi.Core;
using Mafi.Core.Buildings.RainwaterHarvesters;
using Mafi.Core.Buildings.Storages;
using Mafi.Core.Buildings.Offices;
using Mafi.Core.Buildings.VehicleDepots;
using Mafi.Core.Trains;
using Mafi.Core.Buildings.Waste;
using Mafi.Core.Entities.Static.Layout;
using Mafi.Core.Factory.Datacenters;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Factory.NuclearReactors;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Maintenance;
using Mafi.Core.Prototypes;
using System.Collections.Generic;
using System.Linq;
using static Mafi.Core.Factory.NuclearReactors.NuclearReactorProto;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class ProductQuantityData
	{
		public readonly string Id;
		public readonly int Quantity;

		public ProductQuantityData(RecipeProduct product)
		{
			Id = product.Product.Id.ToString();
			Quantity = product.Quantity.Value;
		}

		public ProductQuantityData(ProductQuantity product)
		{
			Id = product.Product.Id.ToString();
			Quantity = product.Quantity.Value;
		}
	}

	internal class ProductQuantityFloatData
	{
		public readonly string Id;
		public readonly Fix32 Quantity;

		public ProductQuantityFloatData(MaintenanceCosts costs)
		{
			Id = costs.Product.Id.ToString();
			Quantity = costs.MaintenancePerMonth.Value;
		}
	}

	internal class RecipeData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;
		public readonly ProductQuantityData[] Inputs = new ProductQuantityData[0];
		public readonly ProductQuantityData[] Outputs = new ProductQuantityData[0];

		public RecipeData(IRecipeForUi recipe, Proto.Str fallbackName)
		{
			Id = recipe.Id.ToString();
			if (recipe is RecipeProto)
			{
				Name = ((RecipeProto)recipe).Strings;
			}
			else if (recipe.SourceRecipe.ValueOrNull != null)
			{
				Name = recipe.SourceRecipe.ValueOrNull.Strings;
			}
			else
			{
				Name = fallbackName;
			}
			DurationTicks = recipe.Duration.Ticks;
			Duration = recipe.Duration.Seconds;

			Inputs = recipe.AllUserVisibleInputs.ToLyst(p => new ProductQuantityData(p)).ToArray();
			Outputs = recipe.AllUserVisibleOutputs.ToLyst(p => new ProductQuantityData(p)).ToArray();
		}
	}

	internal class MachineData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int Workers;
		public readonly ProductQuantityData[] ConstructionCost = new ProductQuantityData[0];
		public readonly ProductQuantityFloatData MaintenanceCost;
		public int ElectricityConsumed;
		public int ElectricityGenerated;
		public int ComputingConsumed;
		public int ComputingGenerated = 0;
		public readonly string PrevTier;
		public readonly string NextTier;
		public readonly RecipeData[] Recipes = new RecipeData[0];

		public MachineData(MachineProto machine) : this(machine, machine.TierData, machine.RecipesForUi.AsEnumerable())
		{
			ElectricityConsumed = machine.ElectricityConsumed.Value;
			ComputingConsumed = machine.ComputingConsumed.Value;
		}

		public MachineData(ElectricityGeneratorFromMechPowerProto generator) : this(generator, generator.TierData, new IRecipeForUi[] { generator })
		{
			ElectricityGenerated = generator.OutputElectricity.Value;
		}

		public MachineData(ElectricityGeneratorFromProductProto generator) : this(generator, generator.TierData, new IRecipeForUi[] { generator })
		{
			ElectricityGenerated = generator.OutputElectricity.Value;
		}

		public MachineData(MechPowerGeneratorFromProductProto generator) : this(generator, generator.TierData, new IRecipeForUi[] { generator })
		{
		}

		public MachineData(SolarElectricityGeneratorProto generator) : this(generator, generator.TierData, null)
		{
			ElectricityGenerated = generator.OutputElectricity.Value;
		}

		public MachineData(FlyWheelEntityProto generator) : this(generator, generator.TierData, null)
		{
		}

		public MachineData(NuclearWasteStorageProto storage) : this(storage, storage.TierData, storage.Recipes.AsEnumerable())
		{
		}

		public MachineData(LayoutEntityProto machine, ITierData tierData, IEnumerable<IRecipeForUi> machineRecipes)
		{
			Id = machine.Id.ToString();
			Name = machine.Strings;
			Workers = machine.Costs.Workers;
			ConstructionCost = machine.Costs.BaseConstructionCost.Products.ToLyst().Select(p => new ProductQuantityData(p)).ToArray();
			MaintenanceCost = new ProductQuantityFloatData(machine.Costs.Maintenance);

			PrevTier = tierData?.PreviousTierIndirect.ValueOrNull?.Id.Value;
			NextTier = tierData?.NextTierIndirect.ValueOrNull?.Id.Value;

			if (machineRecipes != null)
			{
				Recipes = machineRecipes.Select((r, index) => new RecipeData(r, machine.Strings)).ToArray();
			}
		}
	}

	internal class ReactorEnrichmentStepData
	{
		public readonly Percent FuelMultiplier;
		public readonly int BreedingRatio;
		public readonly int SteamReductionDiv;

		public ReactorEnrichmentStepData(EnrichmentStepData data)
		{
			FuelMultiplier = data.FuelMultiplier;
			BreedingRatio = data.BreedingRatio;
			SteamReductionDiv = data.SteamReductionDiv;
		}
	}

	internal class ReactorEnrichmentData
	{
		public readonly string InputProduct;
		public readonly string OutputProduct;
		public readonly Fix32 ProcessedPerLevel;
		public readonly Fix32 BuffersCapacity;
		public readonly int DefaultEnrichmentStep;
		public readonly ReactorEnrichmentStepData[] EnrichmentSteps;

		public ReactorEnrichmentData(NuclearReactorProto.EnrichmentData data)
		{
			InputProduct = data.InputProduct.Id.ToString();
			OutputProduct = data.OutputProduct.Id.ToString();
			ProcessedPerLevel = data.ProcessedPerLevel.Value;
			BuffersCapacity = data.BuffersCapacity.Value;
			DefaultEnrichmentStep = data.DefaultEnrichmentStep;
			EnrichmentSteps = data.EnrichmentSteps.AsEnumerable().Select((d, index) => new ReactorEnrichmentStepData(d)).ToArray();
		}
	}

	internal class ReactorFuelData
	{
		public readonly string FuelIn;
		public readonly string SpentFuelOut;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;

		public ReactorFuelData(NuclearReactorProto.FuelData data)
		{
			FuelIn = data.FuelInProto.Id.ToString();
			SpentFuelOut = data.SpentFuelOutProto.Id.ToString();
			DurationTicks = data.Duration.Ticks;
			Duration = data.Duration.Seconds;
		}
	}

	internal class ReactorData : MachineData
	{
		public readonly int MaxPowerLevel;
		public readonly ProductQuantityData WaterInPerPowerLevel;
		public readonly ProductQuantityData SteamOutPerPowerLevel;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;
		public readonly Fix32 FuelCapacity;
		public readonly Fix32 MinFuelToOperate;
		public readonly ReactorFuelData[] FuelPairs;
		public readonly string CoolantIn;
		public readonly string CoolantOut;
		public readonly ReactorEnrichmentData Enrichment;

		public ReactorData(NuclearReactorProto machine) : base(machine, machine.TierData, machine.Recipes.AsEnumerable())
		{
			ComputingConsumed = machine.ComputingConsumed.Value;
			MaxPowerLevel = machine.MaxPowerLevel;
			WaterInPerPowerLevel = new ProductQuantityData(machine.WaterInPerPowerLevel);
			SteamOutPerPowerLevel = new ProductQuantityData(machine.SteamOutPerPowerLevel);
			DurationTicks = machine.ProcessDuration.Ticks;
			Duration = machine.ProcessDuration.Seconds;
			FuelCapacity = machine.FuelCapacity.Value;
			MinFuelToOperate = machine.MinFuelToOperate.Value;
			FuelPairs = machine.FuelPairs.AsEnumerable().Select((d, index) => new ReactorFuelData(d)).ToArray();
			CoolantIn = machine.CoolantIn.Id.ToString();
			CoolantOut = machine.CoolantOut.Id.ToString();

			NuclearReactorProto.EnrichmentData enrichmentData = machine.Enrichment.ValueOrNull;
			if (enrichmentData != null)
			{
				Enrichment = new ReactorEnrichmentData(enrichmentData);
			}
		}
	}

	internal class WasteSortingPlantData : MachineData
	{
		public readonly ProductQuantityData[] SupportedInputs;
		public readonly int InputBuffersCapacity;
		public readonly int OutputBuffersCapacity;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;

		public WasteSortingPlantData(WasteSortingPlantProto machine) : base(machine, machine.TierData, machine.Recipes.AsEnumerable())
		{
			ElectricityConsumed = machine.ElectricityConsumed.Value;
			SupportedInputs = machine.SupportedInputs.AsEnumerable().Select(p => new ProductQuantityData(p)).ToArray();
			InputBuffersCapacity = machine.InputBuffersCapacity.Value;
			OutputBuffersCapacity = machine.OutputBuffersCapacity.Value;
			DurationTicks = machine.Duration.Ticks;
			Duration = machine.Duration.Seconds;
		}
	}

	internal class RainwaterHarvesterData : MachineData
	{
		public readonly string WaterProto;
		public readonly int Capacity;
		public readonly Fix32 WaterCollectedPerDay;

		public RainwaterHarvesterData(RainwaterHarvesterProto machine) : base(machine, null, new IRecipeForUi[] { machine.Recipe })
		{
			WaterProto = machine.WaterProto.Id.ToString();
			Capacity = machine.Capacity.Value;
			WaterCollectedPerDay = machine.WaterCollectedPerDay.Value;
		}
	}

	internal class DataCenterData : MachineData
	{
		public readonly int RacksCapacity;
		public readonly string CoolantIn;
		public readonly string CoolantOut;
		public readonly int CoolantCapacity;
		public readonly string CoolantInPorts;
		public readonly string CoolantOutPorts;

		public DataCenterData(DataCenterProto machine) : base(machine, null, new IRecipeForUi[] { machine.Recipe })
		{
			RacksCapacity = machine.RacksCapacity;
			CoolantIn = machine.CoolantIn.Id.ToString();
			CoolantOut = machine.CoolantOut.Id.ToString();
			CoolantCapacity = machine.CoolantCapacity.Value;
			CoolantInPorts = new string(machine.CoolantInPorts.AsEnumerable().ToArray());
			CoolantOutPorts = new string(machine.CoolantOutPorts.AsEnumerable().ToArray());
		}
	}

	internal class RelativeTilePositionData
	{
		public readonly Fix32 X;
		public readonly Fix32 Y;

		public RelativeTilePositionData(RelTile2f position)
		{
			X = position.X;
			Y = position.Y;
		}
	}

	internal class VehicleDepotData : MachineData
	{
		public readonly int SpawnIntervalTicks;
		public readonly Fix32 SpawnInterval;
		public readonly int DoorOpenDurationTicks;
		public readonly Fix32 DoorOpenDuration;
		public readonly RelativeTilePositionData SpawnPosition;
		public readonly RelativeTilePositionData SpawnDriveTargetPosition;
		public readonly Fix32 SpawnDirection;
		public readonly RelativeTilePositionData DespawnPosition;
		public readonly RelativeTilePositionData DespawnDriveTargetPosition;
		public readonly string[] BuildableEntities;

		public VehicleDepotData(VehicleDepotProto depot) : base(depot, depot.TierData, new IRecipeForUi[0])
		{
			ElectricityConsumed = depot.ElectricityConsumed.Value;
			ComputingConsumed = depot.ComputingConsumed.Value;
			SpawnIntervalTicks = depot.SpawnInterval.Ticks;
			SpawnInterval = depot.SpawnInterval.Seconds;
			DoorOpenDurationTicks = depot.DoorOpenDuration.Ticks;
			DoorOpenDuration = depot.DoorOpenDuration.Seconds;
			SpawnPosition = new RelativeTilePositionData(depot.SpawnPosition);
			SpawnDriveTargetPosition = new RelativeTilePositionData(depot.SpawnDriveTargetPosition);
			SpawnDirection = depot.SpawnDirection.Degrees;
			DespawnPosition = new RelativeTilePositionData(depot.DespawnPosition);
			DespawnDriveTargetPosition = new RelativeTilePositionData(depot.DespawnDriveTargetPosition);
			BuildableEntities = depot.BuildableEntities.AsEnumerable().Select(e => e.Id.ToString()).ToArray();
		}
	}

	internal class TrainDepotData : MachineData
	{
		public readonly int MaxStoredOfEachCarType;
		public readonly int NumServiceLanes;
		public readonly int TrainLengthLimit;
		public readonly int DoorOpenDurationTicks;
		public readonly Fix32 DoorOpenDuration;
		public readonly Fix32 MaxSpeedTilesPerTick;

		public TrainDepotData(TrainDepotProto depot) : base(depot, depot.TierData, new IRecipeForUi[0])
		{
			ElectricityConsumed = depot.ElectricityConsumed.Value;
			MaxStoredOfEachCarType = depot.MaxStoredOfEachCarType;
			NumServiceLanes = depot.NumServiceLanes;
			TrainLengthLimit = depot.TrainLengthLimit.Value;
			DoorOpenDurationTicks = depot.DoorOpenDuration.Ticks;
			DoorOpenDuration = depot.DoorOpenDuration.Seconds;
			MaxSpeedTilesPerTick = depot.MaxSpeedTilesPerTick.Value;
		}
	}

	internal class OfficeBuildingData : MachineData
	{
		public readonly ProductQuantityData ConsumedPerRecipe;
		public readonly string OutputProduct;
		public readonly int InputBufferCapacity;
		public readonly int OutputBufferCapacity;
		public readonly int DurationForRecipeTicks;
		public readonly Fix32 DurationForRecipe;
		public readonly int MaxComputingBoostSteps;
		public readonly int[] ComputingCostPerBoostStep;
		public readonly Percent[] BonusPointsPerBoostStep;

		public OfficeBuildingData(OfficeBuildingProto office) : base(office, office.TierData, new IRecipeForUi[] { office.Recipe })
		{
			ElectricityConsumed = office.ElectricityConsumed.Value;
			ConsumedPerRecipe = new ProductQuantityData(office.ConsumedPerRecipe);
			OutputProduct = office.OutputProduct.Id.ToString();
			InputBufferCapacity = office.InputBufferCapacity.Value;
			OutputBufferCapacity = office.OutputBufferCapacity.Value;
			DurationForRecipeTicks = office.DurationForRecipe.Ticks;
			DurationForRecipe = office.DurationForRecipe.Seconds;
			MaxComputingBoostSteps = office.MaxComputingBoostSteps;

			ComputingCostPerBoostStep = new int[office.MaxComputingBoostSteps];
			BonusPointsPerBoostStep = new Percent[office.MaxComputingBoostSteps];
			for (int i = 0; i < office.MaxComputingBoostSteps; i++)
			{
				int step = i + 1;
				ComputingCostPerBoostStep[i] = office.GetComputingPerLevel(step).Value;
				BonusPointsPerBoostStep[i] = office.GetBonusPointsPerBonusStep(step);
			}
		}
	}

	internal class ServerRackData


	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int ConsumedPowerPerTick;
		public readonly int CreatedComputingPerTick;
		public readonly ProductQuantityData ProductToAddThis;
		public readonly ProductQuantityData ProductToRemoveThis;
		public readonly Fix32 CoolantInPerMonth;
		public readonly Fix32 CoolantOutPerMonth;
		public readonly Fix32 Maintenance;

		public ServerRackData(ServerRackProto machine)
		{
			Id = machine.Id.ToString();
			Name = machine.Strings;
			ConsumedPowerPerTick = machine.ConsumedPowerPerTick.Value;
			CreatedComputingPerTick = machine.CreatedComputingPerTick.Value;
			ProductToAddThis = new ProductQuantityData(machine.ProductToAddThis);
			ProductToRemoveThis = new ProductQuantityData(machine.ProductToRemoveThis);
			CoolantInPerMonth = machine.CoolantInPerMonth.Value;
			CoolantOutPerMonth = machine.CoolantOutPerMonth.Value;
			Maintenance = machine.Maintenance.Value;
		}
	}
}
