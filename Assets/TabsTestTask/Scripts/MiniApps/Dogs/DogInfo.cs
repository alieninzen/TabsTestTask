using System;
using System.Collections.Generic;
namespace DogInfo
{

    [Serializable]
    public class BreedListResponse
    {
        public List<BreedData> data;
    }

    [Serializable]
    public class BreedData
    {
        public string id;
        public string type;
        public BreedAttributes attributes;
    }

    [Serializable]
    public class BreedAttributes
    {
        public string name;
        public string description;
    }

    // --- Для случайного факта (/v2/facts) ---
    [Serializable]
    public class FactResponse
    {
        public List<FactData> data;
    }

    [Serializable]
    public class FactData
    {
        public string id;
        public string type;
        public FactAttributes attributes;
    }

    [Serializable]
    public class FactAttributes
    {
        public string body; // Здесь лежит сам текст факта
    }
}