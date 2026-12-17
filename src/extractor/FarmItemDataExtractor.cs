using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Products;
using System.Collections.Generic;
using System.Linq;

namespace CaptainOfData
{
	internal class FarmItemDataExtractor : DataExtractor
	{
		public FarmItemDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "farm_item")
		{
		}

		public override void ExtractData()
		{
			IEnumerable<CropProto> crops = _protosDb.All<CropProto>().ToLyst();
			foreach (CropProto crop in crops)
			{
				ExtractImage(crop.Id.ToString(), crop.IconPath);
			}

			IEnumerable<ProductProto> fertilizers = _protosDb.Filter<ProductProto>(delegate (ProductProto product)
			{
				return product.GetParam<FertilizerProductParam>().Value != null;
			});
			ProductProto[] fertilizersArray = fertilizers.ToArray();
			foreach (ProductProto fertilizer in fertilizersArray)
			{
				ExtractImage(fertilizer.Id.ToString(), fertilizer.IconPath);
			}

			_jsonWriter.WriteStartObject();

			_jsonWriter.WritePropertyName("crop");
			_jsonWriter.WriteStartArray();
			foreach (CropProto crop in crops)
			{
				_jsonSerializer.Serialize(_jsonWriter, new CropData(crop));
			}
			_jsonWriter.WriteEndArray();

			_jsonWriter.WritePropertyName("fertilizer");
			_jsonWriter.WriteStartArray();
			foreach (ProductProto fertilizer in fertilizersArray)
			{
				Option<FertilizerProductParam> fertilizerParam = fertilizer.GetParam<FertilizerProductParam>();
				_jsonSerializer.Serialize(_jsonWriter, new FertilizerData(fertilizer, fertilizerParam.Value));
			}
			_jsonWriter.WriteEndArray();

			_jsonWriter.WriteEndObject();
		}
	}
}
