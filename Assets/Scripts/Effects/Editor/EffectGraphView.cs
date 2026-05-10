using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using Effects.Runtime;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Effects.Editor
{
    [UxmlElement]
    public partial class EffectGraphView : GraphView
    {
        private EffectGraph graph;
        private bool _isLoading;

        private static readonly Rect GraphBounds =
            new Rect(-300, -300, 600, 600);

        public EffectGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new ContextualMenuManipulator(BuildContextualMenu));

            var grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            graphViewChanged += OnGraphViewChanged;
        }

        private Vector2 ClampToGraphBounds(Vector2 pos)
        {
            return new Vector2(
                Mathf.Clamp(pos.x, GraphBounds.xMin, GraphBounds.xMax),
                Mathf.Clamp(pos.y, GraphBounds.yMin, GraphBounds.yMax)
            );
        }

        private Vector2 GetPan()
        {
            var t = contentViewContainer.resolvedStyle.translate;
            return new Vector2(t.x, t.y);
        }

        private Vector2 GetCameraCenter()
        {
            Vector2 viewSize = contentRect.size;


            Vector3 pan = GetPan();

            return new Vector2(-pan.x + viewSize.x * 0.5f,
                               -pan.y + viewSize.y * 0.5f);
        }

        private bool IsInvalidConnection(Type from, Type to)
        {
            if (from == null || to == null)
                return true;

            bool fromTemporary = typeof(TemporaryEffect).IsAssignableFrom(from);
            bool toTemporary = typeof(TemporaryEffect).IsAssignableFrom(to);
            bool fromPermanent = typeof(PermanentEffect).IsAssignableFrom(from);
            bool toPermanent = typeof(PermanentEffect).IsAssignableFrom(to);

            return (fromTemporary && toPermanent) ||
                   (toTemporary && fromPermanent);
        }

        private GraphViewChange OnGraphViewChanged(GraphViewChange change)
        {
            if (_isLoading || graph == null)
                return change;

            // ---------- СОЗДАНИЕ СВЯЗЕЙ ----------
            if (change.edgesToCreate != null)
            {
                foreach (var edge in change.edgesToCreate)
                {
                    var from = edge.output.node as EffectNodeView;
                    var to = edge.input.node as EffectNodeView;

                    if (from == null || to == null)
                        continue;

                    var fromType = from.nodeData.GetEffectType();
                    var toType = to.nodeData.GetEffectType();

                    if (IsInvalidConnection(fromType, toType))
                    {
                        Debug.LogError($"Invalid connection: {fromType} → {toType}");
                        edge.input.Disconnect(edge);
                        continue;
                    }

                    graph.edges.Add(new EdgeData
                    {
                        outputNodeGuid = from.nodeData.guid,
                        inputNodeGuid = to.nodeData.guid,
                        portName = edge.input.portName
                    });

                    EditorUtility.SetDirty(graph);
                }
            }

            // ---------- УДАЛЕНИЕ ----------
            if (change.elementsToRemove != null)
            {
                foreach (var element in change.elementsToRemove)
                {
                    // EDGE
                    if (element is Edge edge)
                    {
                        var from = edge.output.node as EffectNodeView;
                        var to = edge.input.node as EffectNodeView;

                        if (from == null || to == null)
                            continue;

                        graph.edges.RemoveAll(e =>
                            e.outputNodeGuid == from.nodeData.guid &&
                            e.inputNodeGuid == to.nodeData.guid &&
                            e.portName == edge.input.portName
                        );
                    }

                    // NODE
                    if (element is EffectNodeView nodeView)
                    {
                        var data = nodeView.nodeData;

                        graph.edges.RemoveAll(e =>
                            e.inputNodeGuid == data.guid ||
                            e.outputNodeGuid == data.guid
                        );

                        graph.nodes.Remove(data);

                        if (data.configuration != null)
                            Undo.DestroyObjectImmediate(data.configuration);

                        Undo.DestroyObjectImmediate(data);
                    }
                }

                EditorUtility.SetDirty(graph);
            }

            return change;
        }

        public new void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);

            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsSubclassOf(typeof(BaseEffect)) && !t.IsAbstract);

            foreach (var type in types)
            {
                string category = type.Namespace?.Replace("Effects.Runtime.", "") ?? "Effects";

                evt.menu.AppendAction(
                    $"{category}/{type.Name.Replace("Effect", "")}",
                    _ => CreateNode(type)
                );
            }
        }

        private void CreateNode(Type effectType)
        {
            if (graph == null)
            {
                EditorUtility.DisplayDialog("Error", "Create or load graph first", "OK");
                return;
            }

            var node = ScriptableObject.CreateInstance<EffectNodeData>();
            node.SetEffectType(effectType);

            Vector2 pos = ClampToGraphBounds(GetCameraCenter());

            node.position = pos;
            node.configuration = node.CreateDefaultConfig(effectType);

            graph.nodes.Add(node);

            AssetDatabase.AddObjectToAsset(node, graph);
            if (node.configuration != null)
                AssetDatabase.AddObjectToAsset(node.configuration, graph);

            EditorUtility.SetDirty(graph);

            var view = new EffectNodeView(node);
            view.SetPosition(new Rect(pos, new Vector2(220, 150)));
            AddElement(view);

            AssetDatabase.SaveAssets();
        }

        private void ResetView()
        {
            UpdateViewTransform(Vector3.zero, Vector3.one);
        }

        public void LoadGraph(EffectGraph newGraph)
        {
            _isLoading = true;
            graph = newGraph;

            DeleteElements(graphElements.ToList());

            if (graph == null)
            {
                _isLoading = false;
                return;
            }

            foreach (var node in graph.nodes)
            {
                var view = new EffectNodeView(node);
                view.SetPosition(new Rect(node.position, new Vector2(220, 150)));
                AddElement(view);
            }

            foreach (var edge in graph.edges)
            {
                var from = GetNodeView(edge.outputNodeGuid);
                var to = GetNodeView(edge.inputNodeGuid);

                if (from == null || to == null)
                    continue;

                var outPort = from.GetOutputPort();
                var inPort = to.GetInputPort(edge.portName);

                if (outPort == null || inPort == null)
                    continue;

                AddElement(outPort.ConnectTo(inPort));
            }

            schedule.Execute(() =>
            {
                // даём UI построиться
                schedule.Execute(() =>
                {
                    FrameAll();
                    _isLoading = false;
                }).ExecuteLater(1);
            });
        }

        private EffectNodeView GetNodeView(string guid)
        {
            return nodes
                .OfType<EffectNodeView>()
                .FirstOrDefault(n => n.nodeData.guid == guid);
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter _)
        {
            var result = new List<Port>();

            ports.ForEach(port =>
            {
                if (port == startPort) return;
                if (port.node == startPort.node) return;
                if (port.direction == startPort.direction) return;

                result.Add(port);
            });

            return result;
        }
    }
}