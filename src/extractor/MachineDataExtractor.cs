using CaptainOfData.Exctractor.Mappers;
using Mafi;
using Mafi.Base.Prototypes.Machines;
using Mafi.Base.Prototypes.Machines.PowerGenerators;
using Mafi.Core.Buildings.Storages;
using Mafi.Core.Factory.Machines;
using System;
using System.Collections.Generic;

namespace CaptainOfData
{
	internal class MachineDataExtractor : DataExtractor
	{
		public MachineDataExtractor(DependencyResolver resolver, ApplicationConfig settings) : base(resolver, settings, "factory_basic")
		{
		}

		public override void ExtractData()
		{
			_jsonWriter.WriteStartObject();
			_jsonWriter.WritePropertyName(_baseFileName);
			_jsonWriter.WriteStartArray();

			ExtractAll(_protosDb.All<MachineProto>(), ExtractMachine);
			ExtractAll(_protosDb.All<ElectricityGeneratorFromMechPowerProto>(), ExtractMechPowerElectricityGenerator);
			ExtractAll(_protosDb.All<ElectricityGeneratorFromProductProto>(), ExtractProductElectricityGenerator);
			ExtractAll(_protosDb.All<MechPowerGeneratorFromProductProto>(), ExtractMechPowerGenerator);
			ExtractAll(_protosDb.All<SolarElectricityGeneratorProto>(), ExtractSolarGenerator);
			ExtractAll(_protosDb.All<FlyWheelEntityProto>(), ExtractFlywheel);
			ExtractAll(_protosDb.All<NuclearWasteStorageProto>(), ExtractNuclearWasteStorage);

			_jsonWriter.WriteEndArray();
			_jsonWriter.WriteEndObject();
		}

		private void ExtractAll<T>(IEnumerable<T> enumerable, Action<T> extractor)
		{
			foreach (T obj in enumerable)
			{
				extractor(obj);
			}
		}

		private void ExtractMachine(MachineProto machine)
		{
			ExtractImage(machine.Id.ToString(), machine.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(machine));
		}

		private void ExtractMechPowerElectricityGenerator(ElectricityGeneratorFromMechPowerProto generator)
		{
			ExtractImage(generator.Id.ToString(), generator.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(generator));
		}

		private void ExtractProductElectricityGenerator(ElectricityGeneratorFromProductProto generator)
		{
			ExtractImage(generator.Id.ToString(), generator.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(generator));
		}

		private void ExtractMechPowerGenerator(MechPowerGeneratorFromProductProto generator)
		{
			ExtractImage(generator.Id.ToString(), generator.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(generator));
		}

		private void ExtractSolarGenerator(SolarElectricityGeneratorProto generator)
		{
			ExtractImage(generator.Id.ToString(), generator.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(generator));
		}

		private void ExtractFlywheel(FlyWheelEntityProto generator)
		{
			ExtractImage(generator.Id.ToString(), generator.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(generator));
		}

		private void ExtractNuclearWasteStorage(NuclearWasteStorageProto storage)
		{
			ExtractImage(storage.Id.ToString(), storage.IconPath);
			_jsonSerializer.Serialize(_jsonWriter, new MachineData(storage));
		}
	}
}
