using UnityEngine;
using System;
using System.Reflection;
using System.Linq;

namespace Effects.Runtime
{
    public class EffectNodeData : NodeData
    {
        [SerializeField] private string effectTypeName;
        public ConfigurationParams configuration;

        public void SetEffectType(Type type)
        {
            effectTypeName = type.AssemblyQualifiedName;
            title = type.Name.Replace("Effect", "");
        }


        public Type GetEffectType()
        {
            if (string.IsNullOrEmpty(effectTypeName)) return null;
            return Type.GetType(effectTypeName);
        }

        // Создаёт экземпляр эффекта
        public BaseEffect CreateEffect()
        {
            Type effectType = GetEffectType();
            if (effectType == null)
            {
                Debug.LogError($"Effect type not found: {effectTypeName}");
                return null;
            }

            if (configuration == null)
            {
                configuration = CreateDefaultConfig(effectType);
            }

            // Пробуем создать через конструктор с параметром
            var effect = Activator.CreateInstance(effectType) as BaseEffect;
            effect?.SetConfig(configuration);
            effect?.SetNodeGuid(guid);
            

            return effect;
        }

        // В классе EffectNodeData добавьте:

        public bool IsComposer()
        {
            Type effectType = GetEffectType();
            if (effectType == null) return false;

            // Проверяем, является ли эффект композером по имени класса
            return effectType.Name.Contains("Composer");
        }

        public int GetInputPortCount()
        {
            return IsComposer() ? 2 : 0;
        }

        // Создаёт конфигурацию по умолчанию для этого типа эффекта
        public ConfigurationParams CreateDefaultConfig(Type effectType)
        {
            if (effectType == null)
                return null;

            string configTypeName = effectType.Name + "Configuration";

            // ищем тип по всем сборкам
            Type configType = Type.GetType(
                "Effects.Runtime." + configTypeName
            );

            if (configType == null)
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    configType = asm.GetType("Effects.Runtime." + configTypeName);
                    if (configType != null)
                        break;
                }
            }

            if (configType == null)
            {
                Debug.LogError($"Configuration not found: {configTypeName}");
                return null;
            }

            return ScriptableObject.CreateInstance(configType) as ConfigurationParams;
        }
    }
}