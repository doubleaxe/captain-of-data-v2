using Mafi;
using Mafi.Core.Entities.Dynamic;
using Mafi.Core.Prototypes;
using Mafi.Core.Trains;
using Mafi.Core.Vehicles.Excavators;
using Mafi.Core.Vehicles.TreeHarvesters;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using System.Linq;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class FuelTankData
	{
		public readonly string Id;
		public readonly string Product;
		public readonly string SecondaryProduct;
		public readonly string WasteProduct;
		public readonly Percent PollutionPercent;
		public readonly Percent IdleFuelConsumption;
		public readonly int Capacity;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;
		public readonly int PrimaryProductAmount;
		public readonly int SecondaryProductAmount;
		public readonly Fix32 ConsumedPer60;
		public readonly Fix32 SecondaryConsumedPer60;

		public FuelTankData(FuelTankProto tank)
		{
			Id = tank.Id.ToString();
			Product = tank.Product.Id.ToString();
			WasteProduct = tank.WasteProduct.ValueOrNull?.Id.ToString();
			PollutionPercent = tank.PollutionPercent;
			IdleFuelConsumption = tank.IdleFuelConsumption;
			Capacity = tank.Capacity.Value;
			DurationTicks = tank.Duration.Ticks;
			Duration = tank.Duration.Seconds;
			ConsumedPer60 = tank.GetFuelConsumedPer60(Percent.Hundred).Value;
		}

		public FuelTankData(LocomotiveFuelTankProto tank) : this((FuelTankProto)tank)
		{
			SecondaryProduct = tank.SecondaryProduct.ValueOrNull?.Id.ToString();
			PrimaryProductAmount = tank.PrimaryProductAmount.Value;
			SecondaryProductAmount = tank.SecondaryProductAmount.Value;
			SecondaryConsumedPer60 = tank.GetSecondaryFuelConsumedPer60(tank.GetFuelConsumedPer60(Percent.Hundred)).Value;
		}
	}

	internal class VehicleData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int Workers;
		public readonly ProductQuantityData[] ConstructionCost;
		public readonly ProductQuantityFloatData MaintenanceCost;
		public readonly int VehicleQuotaCost;
		public readonly string NextTier;
		public readonly bool IsAmphibious;
		public readonly int BuildDurationTicks;
		public readonly Fix32 BuildDuration;
		public readonly Fix32 MaxForwardsSpeed;
		public readonly Fix32 MaxBackwardsSpeed;
		public readonly Fix32 Acceleration;
		public readonly Fix32 Braking;
		public readonly FuelTankData FuelTank;

		public VehicleData(DrivingEntityProto vehicle)
		{
			Id = vehicle.Id.ToString();
			Name = vehicle.Strings;
			Workers = vehicle.Costs.Workers;
			ConstructionCost = vehicle.Costs.BaseConstructionCost.Products.ToLyst().Select(p => new ProductQuantityData(p)).ToArray();
			MaintenanceCost = new ProductQuantityFloatData(vehicle.Costs.Maintenance);
			VehicleQuotaCost = vehicle.VehicleQuotaCost;
			NextTier = vehicle.NextTier.ValueOrNull?.Id.ToString();
			IsAmphibious = vehicle.IsAmphibious;
			BuildDurationTicks = vehicle.BuildDurationTotal.Ticks;
			BuildDuration = vehicle.BuildDurationTotal.Seconds;
			MaxForwardsSpeed = vehicle.DrivingData.MaxForwardsSpeed.Value;
			MaxBackwardsSpeed = vehicle.DrivingData.MaxBackwardsSpeed.Value;
			Acceleration = vehicle.DrivingData.Acceleration.Value;
			Braking = vehicle.DrivingData.Braking.Value;
			FuelTankProto tank = vehicle.FuelTankProto.ValueOrNull;
			FuelTank = tank != null ? new FuelTankData(tank) : null;
		}
	}

	internal class TruckData : VehicleData
	{
		public readonly int Capacity;
		public readonly string ProductType;
		public readonly string VehicleGroup;

		public TruckData(TruckProto truck) : base(truck)
		{
			Capacity = truck.CapacityBase.Value;
			ProductType = truck.ProductType.HasValue ? truck.ProductType.Value.ToString() : null;
			VehicleGroup = truck.VehicleGroup?.Id.ToString();
		}
	}

	internal class ExcavatorData : VehicleData
	{
		public readonly int Capacity;
		public readonly int MaxMiningDistance;
		public readonly int MaxMiningOceanDepth;

		public ExcavatorData(ExcavatorProto excavator) : base(excavator)
		{
			Capacity = excavator.Capacity.Value;
			MaxMiningDistance = excavator.MaxMiningDistance.Value;
			MaxMiningOceanDepth = excavator.MaxMiningOceanDepth.Value;
		}
	}

	internal class TreeHarvesterData : VehicleData
	{
		public readonly int TreeHarvestDistance;

		public TreeHarvesterData(TreeHarvesterProto harvester) : base(harvester)
		{
			TreeHarvestDistance = harvester.TreeHarvestDistance.Value;
		}
	}

	internal class TreePlanterData : VehicleData
	{
		public readonly int Capacity;
		public readonly string Product;
		public readonly int TreePlantDistance;

		public TreePlanterData(TreePlanterProto planter) : base(planter)
		{
			Capacity = planter.Capacity.Value;
			Product = planter.ProductProto.Id.ToString();
			TreePlantDistance = planter.TreePlantDistance.Value;
		}
	}

	internal class TrainData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int Workers;
		public readonly ProductQuantityData[] ConstructionCost;
		public readonly ProductQuantityFloatData MaintenanceCost;
		public readonly string Type;
		public readonly int CarLength;
		public readonly Fix32 MaxSpeed;
		public readonly Fix32 MassTonsWhenEmpty;
		public readonly Fix32 MassTonsWhenFull;
		public readonly Fix32 BrakingForceKn;
		public readonly int SubCarCount;
		public readonly int BuildDurationTicks;
		public readonly Fix32 BuildDuration;

		public TrainData(TrainCarBaseProto car)
		{
			Id = car.Id.ToString();
			Name = car.Strings;
			Workers = car.Costs.Workers;
			ConstructionCost = car.Costs.BaseConstructionCost.Products.ToLyst().Select(p => new ProductQuantityData(p)).ToArray();
			MaintenanceCost = new ProductQuantityFloatData(car.Costs.Maintenance);
			Type = car.GetType().Name;
			CarLength = car.CarLength.Value;
			MaxSpeed = car.MaxSpeed.Value;
			MassTonsWhenEmpty = car.MassTonsWhenEmpty;
			MassTonsWhenFull = car.MassTonsWhenFull;
			BrakingForceKn = car.BrakingForceKn;
			SubCarCount = car.SubCarCount;
			BuildDurationTicks = car.BuildDurationTotal.Ticks;
			BuildDuration = car.BuildDurationTotal.Seconds;
		}
	}

	internal class LocomotiveData : TrainData
	{
		public readonly int EnginePowerKw;
		public readonly Fix32 StartingTractiveEffort;
		public readonly int ElectricityConsumed;
		public readonly FuelTankData FuelTank;

		public LocomotiveData(LocomotiveProto locomotive) : base(locomotive)
		{
			EnginePowerKw = locomotive.EnginePowerKw.Value;
			StartingTractiveEffort = locomotive.StartingTractiveEffort;
			ElectricityConsumed = locomotive.PowerRequired.Value;
			LocomotiveFuelTankProto tank = locomotive.LocomotiveFuelTankProto.ValueOrNull;
			FuelTank = tank != null ? new FuelTankData(tank) : null;
		}
	}

	internal class CargoWagonData : TrainData
	{
		public readonly int Capacity;
		public readonly int SubCarCapacity;
		public readonly string ProductType;
		public readonly bool IsRadiationShielded;

		public CargoWagonData(CargoWagonProto wagon) : base(wagon)
		{
			Capacity = wagon.Capacity.Value;
			SubCarCapacity = wagon.SubCarCapacity.Value;
			ProductType = wagon.ProductType.ToString();
			IsRadiationShielded = wagon.IsRadiationShielded;
		}
	}
}
