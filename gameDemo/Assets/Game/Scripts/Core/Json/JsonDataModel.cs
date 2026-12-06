using Newtonsoft.Json;

namespace GameDemo
{
    /// <summary>
    /// Optional common base for data models. Models can live beside their gameplay modules; explicitly
    /// annotate each serialized member with JsonProperty("stable_name").
    /// Also put JsonObject(MemberSerialization.OptIn) on each concrete model.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class JsonDataModel { }
}

