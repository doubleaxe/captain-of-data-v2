using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Products;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class ProductDataExtractor : DataExtractor
	{
		public ProductDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "product")
		{
		}

		public override void ExtractData()
		{
			IEnumerable<ProductProto> products = _protosDb.All<ProductProto>();
			_jsonWriter.WriteStartArray();
			foreach (ProductProto product in products)
			{
				_jsonSerializer.Serialize(_jsonWriter, new ProductData(product));

				ExtractImage(product.Id.ToString(), product.IconPath);
			}
			_jsonWriter.WriteEndArray();
		}
	}
}
