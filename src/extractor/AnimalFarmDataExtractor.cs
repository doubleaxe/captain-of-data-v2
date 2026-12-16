using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Farms;

namespace CaptainOfData
{
	internal class AnimalFarmDataExtractor : DataExtractor
	{
		public AnimalFarmDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "animal_farms")
		{
		}

		public override void ExtractData()
		{
			ExtractEnumerable(_protosDb.All<AnimalFarmProto>(), ExtractAnimalFarm);
		}

		private void ExtractAnimalFarm(AnimalFarmProto farm)
		{
			ExtractImage(farm.Id.ToString(), farm.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new AnimalFarmData(farm));
		}
	}
}
