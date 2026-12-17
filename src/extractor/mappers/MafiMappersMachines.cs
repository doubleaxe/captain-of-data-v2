using Mafi;
using Mafi.Base.Prototypes.Machines;
using Mafi.Base.Prototypes.Machines.PowerGenerators;
using Mafi.Core;
using Mafi.Core.Entities.Static.Layout;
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

		public MachineData(LayoutEntityProto machine, ITierData tierData, IEnumerable<IRecipeForUi> machineRecipes)
		{
			Id = machine.Id.ToString();
			Name = machine.Strings;
			Workers = machine.Costs.Workers;
			ConstructionCost = machine.Costs.BaseConstructionCost.Products.ToLyst().Select(p => new ProductQuantityData(p)).ToArray();
			MaintenanceCost = new ProductQuantityFloatData(machine.Costs.Maintenance);

			PrevTier = tierData.PreviousTierIndirect.ValueOrNull?.Id.Value;
			NextTier = tierData.NextTierIndirect.ValueOrNull?.Id.Value;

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
}
