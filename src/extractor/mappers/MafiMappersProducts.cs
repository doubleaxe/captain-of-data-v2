using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class ProductData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly bool IsRadioactive;
		public readonly PartialProductQuantityData SourceProduct;
		public readonly int MaxQuantityPerTransportedProduct;
		public readonly bool IsStorable;
		public readonly int Radioactivity;
		public readonly bool IsWaste;
		public readonly bool IsRecyclable;
		public readonly string Type;

		public ProductData(ProductProto product)
		{
			Id = product.Id.ToString();
			Name = product.Strings;
			IsRadioactive = product.IsRadioactive;
			SourceProduct = product.SourceProduct.IsEmpty ? null : new PartialProductQuantityData(product.SourceProduct);
			MaxQuantityPerTransportedProduct = product.MaxQuantityPerTransportedProduct.Value;
			IsStorable = product.IsStorable;
			Radioactivity = product.Radioactivity;
			IsWaste = product.IsWaste;
			IsRecyclable = product.IsRecyclable;
			Type = product.Type.ToString();
		}
	}
}
