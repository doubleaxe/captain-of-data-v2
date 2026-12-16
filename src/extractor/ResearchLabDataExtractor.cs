using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.ResearchLab;

namespace CaptainOfData
{
	internal class ResearchLabDataExtractor : DataExtractor
	{
		public ResearchLabDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "research_labs")
		{
		}

		public override void ExtractData()
		{
			ExtractEnumerable(_protosDb.All<ResearchLabProto>(), ExtractResearchLab);
		}

		private void ExtractResearchLab(ResearchLabProto lab)
		{
			ExtractImage(lab.Id.ToString(), lab.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new ResearchLabData(lab));
		}
	}
}
