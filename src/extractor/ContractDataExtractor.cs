using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.World.Contracts;

namespace CaptainOfData
{
	internal class ContractDataExtractor : DataExtractor
	{
		public ContractDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "contract")
		{
		}

		public override void ExtractData()
		{
			ExtractEnumerable(_protosDb.All<ContractProto>(), ExtractContract);
		}

		private void ExtractContract(ContractProto contract)
		{
			_jsonSerializer.Serialize(_jsonWriter, new ContractData(contract));
		}
	}
}
