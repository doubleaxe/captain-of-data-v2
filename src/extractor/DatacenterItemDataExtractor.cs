using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Factory.Datacenters;

namespace CaptainOfData
{
	internal class DatacenterItemDataExtractor : DataExtractor
	{
		public DatacenterItemDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "datacenter_item")
		{
		}

		public override void ExtractData()
		{
			_jsonWriter.WriteStartObject();
			_jsonWriter.WritePropertyName("server_rack");
			_jsonWriter.WriteStartArray();
			foreach (ServerRackProto rack in _protosDb.All<ServerRackProto>())
			{
				ExtractImage(rack.Id.ToString(), rack.IconPath);
				_jsonSerializer.Serialize(_jsonWriter, new ServerRackData(rack));
			}
			_jsonWriter.WriteEndArray();
			_jsonWriter.WriteEndObject();
		}
	}
}
