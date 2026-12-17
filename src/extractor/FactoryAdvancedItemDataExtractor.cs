using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Factory.Datacenters;
using Mafi.Core.Products;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CaptainOfData
{
	internal class FactoryAdvancedItemDataExtractor : DataExtractor
	{
		public FactoryAdvancedItemDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "factory_advanced_item")
		{
		}

		public override void ExtractData()
		{
			CropProto[] crops = _protosDb.All<CropProto>().ToArray();
			ProductProto[] fertilizers = _protosDb.Filter<ProductProto>(p => p.GetParam<FertilizerProductParam>().Value != null).ToArray();

			_jsonWriter.WriteStartObject();

			WriteSection("crop", crops, ExtractCrop);
			WriteSection("fertilizer", fertilizers, ExtractFertilizer);
			WriteSection("server_rack", _protosDb.All<ServerRackProto>(), ExtractServerRack);

			_jsonWriter.WriteEndObject();
		}

		private void WriteSection<T>(string key, IEnumerable<T> enumerable, Action<T> extractor)
		{
			_jsonWriter.WritePropertyName(key);
			_jsonWriter.WriteStartArray();
			foreach (T obj in enumerable)
			{
				extractor(obj);
			}
			_jsonWriter.WriteEndArray();
		}

		private void ExtractCrop(CropProto crop)
		{
			ExtractImage(crop.Id.ToString(), crop.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new CropData(crop));
		}

		private void ExtractFertilizer(ProductProto fertilizer)
		{
			ExtractImage(fertilizer.Id.ToString(), fertilizer.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new FertilizerData(fertilizer, fertilizer.GetParam<FertilizerProductParam>().Value));
		}

		private void ExtractServerRack(ServerRackProto rack)
		{
			ExtractImage(rack.Id.ToString(), rack.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new ServerRackData(rack));
		}
	}
}
