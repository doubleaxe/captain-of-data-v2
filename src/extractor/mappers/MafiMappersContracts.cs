using Mafi;
using Mafi.Core.World.Contracts;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class ContractData
	{
		public readonly string Id;
		public readonly string ProductToBuy;
		public readonly int QuantityToBuy;
		public readonly string ProductToPayWith;
		public readonly int QuantityToPayWith;
		public readonly Fix32 UpointsPerMonth;
		public readonly Fix32 UpointsPer100ProductsBought;
		public readonly Fix32 UpointsToEstablish;
		public readonly int MinReputationRequired;

		public ContractData(ContractProto contract)
		{
			Id = contract.Id.ToString();
			ProductToBuy = contract.ProductToBuy.Id.ToString();
			QuantityToBuy = contract.GetQuantityToBuy(100.Percent()).Value;
			ProductToPayWith = contract.ProductToPayWith.Id.ToString();
			QuantityToPayWith = contract.QuantityToPayWith.Value;
			UpointsPerMonth = contract.UpointsPerMonth.Value;
			UpointsPer100ProductsBought = contract.UpointsPer100ProductsBought.Value;
			UpointsToEstablish = contract.UpointsToEstablish.Value;
			MinReputationRequired = contract.MinReputationRequired;
		}
	}
}
