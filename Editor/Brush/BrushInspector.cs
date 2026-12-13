// The MIT License (MIT)
//
// Copyright (c) 2026-present Val Miller
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace SBR.Editor {
    [CustomEditor(typeof(Brush))]
    [NoAutoStaticsCleanup]
    public class BrushInspector : UnityEditor.Editor {
        private const float Size = 0.5f;

        private bool _ctrl = false;

        private static bool _brushMode = true;

        private Brush Brush => target as Brush;

        public override void OnInspectorGUI() {

            if (GUILayout.Button("Export Mesh")) {
                string path = EditorUtility.SaveFilePanelInProject("Save New Mesh", target.name + ".asset", "asset", "Save new asset to file");
                if (path.Length > 0) {
                    AssetDatabase.CreateAsset(Instantiate(Brush.Filter.sharedMesh), path);
                    AssetDatabase.Refresh();
                }
            }

            serializedObject.Update();

            if (Brush._type is Brush.Type.Box or Brush.Type.Slant) {
                DrawPropertiesExcluding(serializedObject, "complexity", "smooth", "mesh", "stepSeparation", "stepHeight", "addBottomStep");
            } else if (Brush._type == Brush.Type.Cylinder) {
                DrawPropertiesExcluding(serializedObject, "stepSeparation", "stepHeight", "addBottomStep", "mesh");
            } else if (Brush._type is Brush.Type.BlockStair or Brush.Type.SlantStair) {
                DrawPropertiesExcluding(serializedObject, "complexity", "smooth", "mesh", "stepHeight");
            } else if (Brush._type == Brush.Type.SeparateStair) {
                DrawPropertiesExcluding(serializedObject, "complexity", "smooth", "mesh");
            } else {
                DrawPropertiesExcluding(serializedObject, "separateMaterials", "size", "textureWorldScale", "textureLocalScale", "complexity", "smooth", "stepSeparation", "stepHeight", "addBottomStep", "mesh");
            }

            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void OnSceneGUI() {
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.LeftControl) {
                _ctrl = true;
            } else if (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.LeftControl) {
                _ctrl = false;
            }

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Tab) {
                _brushMode = !_brushMode;
                Event.current.Use();
                Repaint();
            }

            if (_brushMode) {
                SizeHandle(Vector3.right, Vector3.right, Handles.xAxisColor);
                SizeHandle(Vector3.up, Vector3.up, Handles.yAxisColor);
                SizeHandle(Vector3.forward, Vector3.forward, Handles.zAxisColor);

                SizeHandle(Vector3.right, Vector3.left, Handles.xAxisColor);
                SizeHandle(Vector3.up, Vector3.down, Handles.yAxisColor);
                SizeHandle(Vector3.forward, Vector3.back, Handles.zAxisColor);
            }
        }

        private void SizeHandle(Vector3 axis, Vector3 axisN, Color color) {
            Transform transform = Brush.transform;

            Vector3 worldAxis = transform.TransformDirection(axisN);

            Vector3 center = transform.rotation * (Brush._size / 2);

            Vector3 handlePos = transform.position + center + Vector3.Dot(axis, Brush._size / 2) * worldAxis;
            float handleSize = HandleUtility.GetHandleSize(handlePos) * Size;

            Handles.color = color;

            Vector3 dragPos = CustomHandles.DragHandle(handlePos, worldAxis,
                handleSize, Handles.ConeHandleCap, out CustomHandles.HandleResult result, _ctrl);

            float drag = Vector3.Dot(dragPos - handlePos, worldAxis);

            float diff = -Vector3.Dot(axis, axisN);
            diff = (1.0f + diff) / 2.0f;

            if (result != CustomHandles.HandleResult.Drag) return;

            Undo.RecordObject(Brush, "Brush Edit");
            Undo.RecordObject(Brush.transform, "Brush Edit");

            Brush.transform.position += worldAxis * (drag * diff);
            Brush._size += axis * drag;

            if (drag != 0) {
                Brush.Update();
            }
        }
    }
}
