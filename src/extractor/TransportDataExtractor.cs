using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Entities.Dynamic;
using Mafi.Core.Entities.Ships;
using Mafi.Core.Factory.Transports;
using Mafi.Core.Trains;
using Mafi.Core.Vehicles.Excavators;
using Mafi.Core.Vehicles.RocketTransporters;
using Mafi.Core.Vehicles.TreeHarvesters;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using System;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class TransportDataExtractor : DataExtractor
	{
		public TransportDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "transport")
		{
		}

		public override void ExtractData()
		{
			_jsonWriter.WriteStartObject();

			WriteSection("transport", _protosDb.All<TransportProto>(), ExtractTransport);
			WriteSection("vehicle", _protosDb.Filter<DrivingEntityProto>(v => !(v is ShipProto) && !(v is RocketTransporterProto)), ExtractVehicle);
			WriteSection("train", _protosDb.Filter<TrainCarBaseProto>(c => !(c is CargoWagonProto) && !(c is TenderWagonProto)), ExtractTrain);
			WriteSection("wagon", _protosDb.Filter<TrainCarBaseProto>(c => c is CargoWagonProto || c is TenderWagonProto), ExtractWagon);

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

		private void ExtractTransport(TransportProto transport)
		{
			ExtractImage(transport.Id.ToString(), transport.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new TransportData(transport));
		}

		private void ExtractVehicle(DrivingEntityProto vehicle)
		{
			ExtractImage(vehicle.Id.ToString(), vehicle.IconPath);
			if (vehicle is TruckProto truck)
			{
				_jsonSerializer.Serialize(_jsonWriter, new TruckData(truck));
			}
			else if (vehicle is ExcavatorProto excavator)
			{
				_jsonSerializer.Serialize(_jsonWriter, new ExcavatorData(excavator));
			}
			else if (vehicle is TreeHarvesterProto harvester)
			{
				_jsonSerializer.Serialize(_jsonWriter, new TreeHarvesterData(harvester));
			}
			else if (vehicle is TreePlanterProto planter)
			{
				_jsonSerializer.Serialize(_jsonWriter, new TreePlanterData(planter));
			}
			else
			{
				_jsonSerializer.Serialize(_jsonWriter, new VehicleData(vehicle));
			}
		}

		private void ExtractTrain(TrainCarBaseProto trainCar)
		{
			ExtractImage(trainCar.Id.ToString(), trainCar.IconPath);
			if (trainCar is LocomotiveProto locomotive)
			{
				_jsonSerializer.Serialize(_jsonWriter, new LocomotiveData(locomotive));
			}
			else
			{
				_jsonSerializer.Serialize(_jsonWriter, new TrainData(trainCar));
			}
		}

		private void ExtractWagon(TrainCarBaseProto trainCar)
		{
			ExtractImage(trainCar.Id.ToString(), trainCar.IconPath);
			if (trainCar is CargoWagonProto wagon)
			{
				_jsonSerializer.Serialize(_jsonWriter, new CargoWagonData(wagon));
			}
			else
			{
				_jsonSerializer.Serialize(_jsonWriter, new TrainData(trainCar));
			}
		}
	}
}
