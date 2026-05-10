using UnityEngine;

namespace Effects.Runtime
{
    // Базовый класс для всех узлов графа
    public abstract class NodeData : ScriptableObject
    {
        public string guid = System.Guid.NewGuid().ToString();
        public Vector2 position;
        public string title = "Node";
    }

}