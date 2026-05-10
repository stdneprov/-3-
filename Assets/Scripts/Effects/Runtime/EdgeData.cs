using System;

namespace Effects.Runtime
{
    //  ласс дл€ хранени€ св€зи между узлами (провод)
    [Serializable]
    public class EdgeData
    {
        public string inputNodeGuid;   // GUID узла, в который входит провод
        public string outputNodeGuid;  // GUID узла, из которого выходит провод

        // ћожно добавить дополнительную информацию
        public string portName;
    }
}