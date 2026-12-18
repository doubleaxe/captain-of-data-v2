using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Entities.Static.Layout;

namespace CaptainOfData
{
	internal class CategoryDataExtractor : DataExtractor
	{
		public CategoryDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "category")
		{
		}

		public override void ExtractData()
		{
			ExtractEnumerable(_protosDb.All<ToolbarCategoryProto>(), ExtractCategory);
		}

		private void ExtractCategory(ToolbarCategoryProto category)
		{
			ExtractImage(category.Id.ToString(), category.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new CategoryData(category));
		}
	}
}
