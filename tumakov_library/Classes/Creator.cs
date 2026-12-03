using System;
using System.Collections;

namespace tumakov_library.Classes
{
    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();

        private Creator() { }

        public static int CreateBuild()
        {
            var building = new Building(25, 7, 52, 3);
            _buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static int CreateBuild(double height, byte floors, int apartments, byte entrances)
        {
            var building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        /// <summary>
        /// Удаляет сведения о здании из хеш-таблицы по указанному уникальному номеру здания
        /// </summary>
        /// <param name="buildingNumber">Уникальный номер здания</param>
        /// <returns>Строка с сообщением об успешном удалении сведений о здании</returns>
        /// <exception cref="ArgumentException"></exception>
        public static string DeleteBuild(int buildingNumber)
        {
            if (!_buildings.ContainsKey(buildingNumber))
            {
                throw new ArgumentException($"Здания под номером {buildingNumber} не существует");
            }

            _buildings.Remove(buildingNumber);

            return $"Здание по номеру {buildingNumber} найдено и удалено из списка зданий";
        }

        /// <summary>
        /// Находит и возвращает сведения о здании по указанному уникальному номеру здания
        /// </summary>
        /// <param name="buildingNumber">Уникальный номер здания</param>
        /// <returns>Объект здания</returns>
        /// <exception cref="ArgumentException"></exception>
        public static Building ShowBuilding(int buildingNumber)
        {
            if (!_buildings.ContainsKey(buildingNumber))
            {
                throw new ArgumentException($"Здания под номером {buildingNumber} не существует");
            }

            return (Building)_buildings[buildingNumber];
        }
    }
}