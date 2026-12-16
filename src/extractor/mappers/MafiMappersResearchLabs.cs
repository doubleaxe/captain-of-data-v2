using Mafi;
using Mafi.Core;
using Mafi.Core.Buildings.ResearchLab;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Products;
using System.Linq;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class ResearchLabData : MachineData
	{
		public readonly Fix32 UnityMonthlyCost;
		public readonly string UpointsCategory;
		public readonly int TierIndex;
		public readonly int DurationTicks;
		public readonly Fix32 Duration;
		public readonly Fix32 SciencePerRecipe;
		public readonly Fix32 SciencePerMinute;
		public readonly ProductQuantityData ConsumedPerRecipe;
		public readonly string OutputProduct;
		public readonly int InputBufferCapacity;
		public readonly int OutputBufferCapacity;
		public readonly int? EmissionIntensity;

		public ResearchLabData(ResearchLabProto lab) : base(lab, lab.TierData, lab.Recipes.AsEnumerable())
		{
			ElectricityConsumed = lab.ElectricityConsumed.Value;
			ComputingConsumed = lab.ComputingConsumed.Value;
			UnityMonthlyCost = lab.UnityMonthlyCost.Value;
			UpointsCategory = lab.UpointsCategory.Id.ToString();
			TierIndex = lab.TierIndex;
			DurationTicks = lab.DurationOfRecipe.Ticks;
			Duration = lab.DurationOfRecipe.Seconds;
			SciencePerRecipe = lab.SciencePerRecipe;
			SciencePerMinute = lab.SciencePerMinute;
			ConsumedPerRecipe = lab.ConsumedPerRecipe.IsEmpty ? null : new ProductQuantityData(lab.ConsumedPerRecipe);
			OutputProduct = lab.OutputProduct.HasValue ? lab.OutputProduct.Value.Id.ToString() : null;
			InputBufferCapacity = lab.InputBufferCapacity.Value;
			OutputBufferCapacity = lab.OutputBufferCapacity.Value;
			EmissionIntensity = lab.EmissionIntensity;
		}
	}
}
