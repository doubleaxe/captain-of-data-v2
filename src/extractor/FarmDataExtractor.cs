using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Prototypes;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class FarmDataExtractor : DataExtractor
	{
		public FarmDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "farms")
		{
		}

		public override void ExtractData()
		{
			IEnumerable<CropProto> crops = _protosDb.All<CropProto>().ToLyst();
			foreach (CropProto crop in crops)
			{
				ExtractImage(crop.Id.ToString(), crop.IconPath);
			}
			ExtractEnumerable(_protosDb.All<FarmProto>(), farm => ExtractFarm(farm, crops));
		}

		private void ExtractFarm(FarmProto farm, IEnumerable<CropProto> crops)
		{
			ExtractImage(farm.Id.ToString(), farm.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new FarmData(farm, crops));
		}
	}
}
