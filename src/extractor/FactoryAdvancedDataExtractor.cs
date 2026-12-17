using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Buildings.Offices;
using Mafi.Core.Buildings.RainwaterHarvesters;
using Mafi.Core.Buildings.ResearchLab;
using Mafi.Core.Buildings.VehicleDepots;
using Mafi.Core.Trains;
using Mafi.Core.Buildings.Waste;
using Mafi.Core.Factory.Datacenters;
using Mafi.Core.Factory.NuclearReactors;
using System;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class FactoryAdvancedDataExtractor : DataExtractor
	{
		public FactoryAdvancedDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "factory_advanced")
		{
		}

		public override void ExtractData()
		{
			_jsonWriter.WriteStartObject();

			WriteSection("farm", _protosDb.All<FarmProto>(), ExtractFarm);
			WriteSection("animal_farm", _protosDb.All<AnimalFarmProto>(), ExtractAnimalFarm);
			WriteSection("reactor", _protosDb.All<NuclearReactorProto>(), ExtractReactor);
			WriteSection("research_lab", _protosDb.All<ResearchLabProto>(), ExtractResearchLab);
			WriteSection("waste_sorting_plant", _protosDb.All<WasteSortingPlantProto>(), ExtractWasteSortingPlant);
			WriteSection("rainwater_harvester", _protosDb.All<RainwaterHarvesterProto>(), ExtractRainwaterHarvester);
			WriteSection("data_center", _protosDb.All<DataCenterProto>(), ExtractDataCenter);
			WriteSection("vehicle_depot", _protosDb.All<VehicleDepotProto>(), ExtractVehicleDepot);
			WriteSection("train_depot", _protosDb.All<TrainDepotProto>(), ExtractTrainDepot);
			WriteSection("office", _protosDb.All<OfficeBuildingProto>(), ExtractOffice);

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

		private void ExtractFarm(FarmProto farm)
		{
			ExtractImage(farm.Id.ToString(), farm.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new FarmData(farm));
		}

		private void ExtractAnimalFarm(AnimalFarmProto farm)
		{
			ExtractImage(farm.Id.ToString(), farm.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new AnimalFarmData(farm));
		}

		private void ExtractReactor(NuclearReactorProto reactor)
		{
			ExtractImage(reactor.Id.ToString(), reactor.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new ReactorData(reactor));
		}

		private void ExtractResearchLab(ResearchLabProto lab)
		{
			ExtractImage(lab.Id.ToString(), lab.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new ResearchLabData(lab));
		}

		private void ExtractWasteSortingPlant(WasteSortingPlantProto plant)
		{
			ExtractImage(plant.Id.ToString(), plant.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new WasteSortingPlantData(plant));
		}

		private void ExtractRainwaterHarvester(RainwaterHarvesterProto harvester)
		{
			ExtractImage(harvester.Id.ToString(), harvester.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new RainwaterHarvesterData(harvester));
		}

		private void ExtractDataCenter(DataCenterProto dataCenter)
		{
			ExtractImage(dataCenter.Id.ToString(), dataCenter.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new DataCenterData(dataCenter));
		}

		private void ExtractVehicleDepot(VehicleDepotProto vehicleDepot)
		{
			ExtractImage(vehicleDepot.Id.ToString(), vehicleDepot.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new VehicleDepotData(vehicleDepot));
		}

		private void ExtractTrainDepot(TrainDepotProto trainDepot)
		{
			ExtractImage(trainDepot.Id.ToString(), trainDepot.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new TrainDepotData(trainDepot));
		}

		private void ExtractOffice(OfficeBuildingProto office)
		{
			ExtractImage(office.Id.ToString(), office.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new OfficeBuildingData(office));
		}
	}
}
