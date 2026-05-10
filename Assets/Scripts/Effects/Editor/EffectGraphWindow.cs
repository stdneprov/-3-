using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using Effects.Runtime;

namespace Effects.Editor
{
    public class EffectGraphWindow : EditorWindow
    {
        private EffectGraphView graphView;
        private EffectGraph currentGraph;

        [MenuItem("Window/Effects/Graph Editor")]
        public static void OpenWindow()
        {
            var wnd = GetWindow<EffectGraphWindow>();
            wnd.titleContent = new GUIContent("Effect Graph");
            wnd.minSize = new Vector2(800, 600);
        }

        private void OnEnable()
        {
            graphView = new EffectGraphView();
            graphView.StretchToParentSize();

            rootVisualElement.Add(graphView);

            var toolbar = new Toolbar();

            var createBtn = new Button(() => CreateNewGraph()) { text = "New Graph" };
            toolbar.Add(createBtn);

            var loadBtn = new Button(() => LoadGraph()) { text = "Load Graph" };
            toolbar.Add(loadBtn);

            rootVisualElement.Add(toolbar);

            if (currentGraph != null)
            {
                graphView.LoadGraph(currentGraph);
            }
        }

        private void OnDisable()
        {
            rootVisualElement.Remove(graphView);
        }

        private void CreateNewGraph()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Save Graph",
                "NewEffectGraph",
                "asset",
                "Save Effect Graph"
            );

            if (string.IsNullOrEmpty(path)) return;

            var graph = ScriptableObject.CreateInstance<EffectGraph>();
            AssetDatabase.CreateAsset(graph, path);
            AssetDatabase.SaveAssets();

            currentGraph = graph;
            graphView.LoadGraph(graph);
        }

        // Загрузка существующего графа
        private void LoadGraph()
        {
            string path = EditorUtility.OpenFilePanel(
                "Load Graph",
                "Assets",
                "asset"
            );

            if (string.IsNullOrEmpty(path)) return;

            if (!path.StartsWith(Application.dataPath))
            {
                Debug.LogWarning("Выберите файл внутри папки Assets!");
                return;
            }

            string assetPath = "Assets" + path.Substring(Application.dataPath.Length);
            var graph = AssetDatabase.LoadAssetAtPath<EffectGraph>(assetPath);

            if (graph != null)
            {
                currentGraph = graph;
                graphView.LoadGraph(graph);
            }
            else
            {
                Debug.LogError("Не удалось загрузить граф!");
            }
        }
    }
}