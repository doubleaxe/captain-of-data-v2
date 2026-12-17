using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Factory.Transports;

namespace CaptainOfData
{
	internal class TransportDataExtractor : DataExtractor
	{
		public TransportDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "transport")
		{
		}

		public override void ExtractData()
		{
			ExtractEnumerable(_protosDb.All<TransportProto>(), ExtractTransport);
		}

		private void ExtractTransport(TransportProto transport)
		{
			ExtractImage(transport.Id.ToString(), transport.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new TransportData(transport));
		}
	}
}
