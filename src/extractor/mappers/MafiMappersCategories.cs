using Mafi;
using Mafi.Core.Entities.Static.Layout;
using Mafi.Core.Prototypes;
using System.Collections.Generic;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class CategoryData
	{
		public readonly string Id;
		public readonly Proto.Str Name;
		public readonly float Order;
		public readonly string ParentCategory;
		public readonly string[] Subcategories;

		public CategoryData(ToolbarCategoryProto category)
		{
			Id = category.Id.ToString();
			Name = category.Strings;
			Order = category.Order;
			ParentCategory = category.ParentCategory.ValueOrNull?.Id.ToString();
			List<string> subcategories = new List<string>();
			foreach (ToolbarCategoryProto subcategory in category.Subcategories)
			{
				subcategories.Add(subcategory.Id.ToString());
			}
			Subcategories = subcategories.ToArray();
		}
	}
}
