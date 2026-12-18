using Mafi;
using Mafi.Core.Factory.Transports;
using Mafi.Core.Prototypes;
using System.Linq;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class TransportData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly int Workers;
		public readonly ProductQuantityData[] ConstructionCost = new ProductQuantityData[0];
		public readonly ProductQuantityFloatData MaintenanceCost;
		public readonly string PrevTier;
		public readonly string NextTier;
		public readonly string[] Categories = new string[0];
		public readonly int ConstructionDurationTicks;
		public readonly Fix32 ConstructionDuration;
		public readonly int MaxQuantityPerTransportedProduct;
		public readonly Fix32 TransportedProductsSpacing;
		public readonly Fix32 SpeedPerTick;
		public readonly Fix32 ThroughputPerTick;
		public readonly int ThroughputPer60;
		public readonly int ProductSpacingWaypoints;
		public readonly Fix32 ProductSpacing;
		public readonly bool CanGoUpDown;
		public readonly bool CanBeBuried;
		public readonly int BaseElectricityCost;
		public readonly bool AllowMixedProducts;

		public TransportData(TransportProto machine)
		{
			Id = machine.Id.ToString();
			Name = machine.Strings;
			Workers = machine.Costs.Workers;
			ConstructionCost = machine.Costs.BaseConstructionCost.Products.ToLyst().Select(p => new ProductQuantityData(p)).ToArray();
			MaintenanceCost = new ProductQuantityFloatData(machine.Costs.Maintenance);
			PrevTier = machine.TierData.PreviousTierIndirect.ValueOrNull?.Id.Value;
			NextTier = machine.TierData.NextTierIndirect.ValueOrNull?.Id.Value;
			Categories = machine.Graphics.Categories.Select(c => c.CategoryProto.Id.ToString()).ToArray();
			ConstructionDurationTicks = machine.ConstructionDurationPerProduct.Ticks;
			ConstructionDuration = machine.ConstructionDurationPerProduct.Seconds;
			MaxQuantityPerTransportedProduct = machine.MaxQuantityPerTransportedProduct.Value;
			TransportedProductsSpacing = machine.TransportedProductsSpacing.Value;
			SpeedPerTick = machine.SpeedPerTick.Value;
			ThroughputPerTick = machine.ThroughputPerTick.Value;
			ThroughputPer60 = machine.ThroughputPer60.Value;
			ProductSpacingWaypoints = machine.ProductSpacingWaypoints;
			ProductSpacing = machine.ProductSpacing.Value;
			CanGoUpDown = machine.CanGoUpDown;
			CanBeBuried = machine.CanBeBuried;
			BaseElectricityCost = machine.BaseElectricityCost.Value;
			AllowMixedProducts = machine.AllowMixedProducts;
		}
	}
}
