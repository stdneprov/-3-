using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using Effects.Runtime;
using System.Reflection;
using System;

namespace Effects.Editor
{
    public class EffectNodeView : Node
    {
        public EffectNodeData nodeData;
        private Port inputPort1;
        private Port inputPort2;
        private Port outputPort;
        private SerializedObject serializedConfig;
        public EffectNodeView(EffectNodeData data)
        {
            nodeData = data;
            title = nodeData.title;

            // НАСТРОЙКА РАЗМЕРОВ УЗЛА
            style.minWidth = 220;
            style.minHeight = 150;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;

            SetPosition(new Rect(nodeData.position, new Vector2(220, 150)));

            CreatePorts();
            CreateInspector();

            RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            Debug.Log(nodeData.configuration);
        }

        public static bool HasAttribute<T>(SerializedProperty property) where T : Attribute
        {
            var targetObject = property.serializedObject.targetObject;
            var type = targetObject.GetType();

            var field = type.GetField(property.name,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);

            if (field == null)
                return false;

            return Attribute.IsDefined(field, typeof(T));
        }

        private void CreateInspector()
        {
            extensionContainer.Clear();

            if (nodeData.configuration == null)
                return;

            serializedConfig = new SerializedObject(nodeData.configuration);

            DrawInspector();
        }

        private void DrawInspector()
        {
            extensionContainer.Clear();

            if (nodeData.configuration == null)
                return;

            serializedConfig.Update();

            var iterator = serializedConfig.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.name == "m_Script")
                    continue;

                if (HasAttribute<GraphAssetField>(iterator))
                {
                    var graphProp = iterator.Copy();

                    var graphField = new ObjectField("Effect Graph")
                    {
                        objectType = typeof(EffectGraph),
                        value = graphProp.objectReferenceValue
                    };

                    graphField.RegisterValueChangedCallback(evt =>
                    {
                        graphProp.objectReferenceValue = evt.newValue;
                        serializedConfig.ApplyModifiedProperties();
                    });

                    extensionContainer.Add(graphField);
                    Debug.Log("graph");
                    continue;
                }

                var field = new PropertyField(iterator.Copy());
                field.Bind(serializedConfig);

                extensionContainer.Add(field);
            }

            serializedConfig.ApplyModifiedProperties();

            RefreshExpandedState();
            RefreshPorts();
        }

        public void RefreshInspector()
        {
            if (serializedConfig == null)
                return;

            DrawInspector();
        }

        private void CreatePorts()
        {
            // Проверяем, является ли эффект композером
            bool isComposer = nodeData.title.Contains("Composer");

            if (isComposer)
            {
                // === КОМПОЗЕР: 2 входа + 1 выход ===

                // Вход 1
                inputPort1 = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(object));
                inputPort1.portName = "In 1";
                inputContainer.Add(inputPort1);

                // Вход 2
                inputPort2 = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(object));
                inputPort2.portName = "In 2";
                inputContainer.Add(inputPort2);
            }
            else
            {
                // === ОБЫЧНЫЙ ЭФФЕКТ: только выход ===
                // (входные порты не создаём)
            }

            // Выходной порт (есть у всех)
            outputPort = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(object));
            outputPort.portName = "Out";
            outputContainer.Add(outputPort);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            nodeData.position = GetPosition().position;
            EditorUtility.SetDirty(nodeData);
            RefreshInspector();
        }

        public Port GetOutputPort()
        {
            return outputPort;
        }

        public Port GetInputPort(string portName)
        {
            if (inputPort1 != null && inputPort1.portName == portName)
                return inputPort1;

            if (inputPort2 != null && inputPort2.portName == portName)
                return inputPort2;

            return null;
        }
    }
}