using CaptainOfData.Exctractor.Mappers;
using Mafi;

namespace CaptainOfData
{
	internal class VersionDataExtractor : DataExtractor
	{
		public VersionDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "version")
		{
		}

		public override void ExtractData()
		{
			_jsonSerializer.Serialize(_jsonWriter, new VersionData());
		}
	}
}
