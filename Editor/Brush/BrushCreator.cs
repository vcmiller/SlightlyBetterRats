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

using Infohazard.Core;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEditor;

namespace SBR.Editor {
    [NoAutoStaticsCleanup]
    public static class BrushCreator {
        private static Material _defaultMat;

        private static Material DefaultMat {
            get {
                if (_defaultMat) return _defaultMat;

                MeshRenderer mr = GameObject.CreatePrimitive(PrimitiveType.Cube).GetComponent<MeshRenderer>();
                _defaultMat = mr.sharedMaterial;
                Object.DestroyImmediate(mr.gameObject);

                return _defaultMat;
            }
        }

        [MenuItem("Tools/Infohazard/Create/Box Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Box")]
        public static void CreateBoxBrush() {
            CreateBrush(Brush.Type.Box);
        }

        [MenuItem("Tools/Infohazard/Create/Slant Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Slant")]
        public static void CreateSlantBrush() {
            CreateBrush(Brush.Type.Slant);
        }

        [MenuItem("Tools/Infohazard/Create/Cylinder Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Cylinder")]
        public static void CreateCyllinderBrush() {
            CreateBrush(Brush.Type.Cylinder);
        }

        [MenuItem("Tools/Infohazard/Create/Block Stair Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Block Stair")]
        public static void CreateBlockStairBrush() {
            CreateBrush(Brush.Type.BlockStair);
        }

        [MenuItem("Tools/Infohazard/Create/Slant Stair Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Slant Stair")]
        public static void CreateSlantStairBrush() {
            CreateBrush(Brush.Type.SlantStair);
        }

        [MenuItem("Tools/Infohazard/Create/Separate Stair Brush", priority = 160)]
        [MenuItem("GameObject/3D Object/Brush/Separate Stair")]
        public static void CreateSeparateStairBrush() {
            CreateBrush(Brush.Type.SeparateStair);
        }

        private static void CreateBrush(Brush.Type type) {
            GameObject brushObj = new(type + " Brush") {
                isStatic = true,
            };

            if (Selection.activeGameObject) {
                brushObj.transform.SetParentAndReset(Selection.activeGameObject.transform);
            }

            Brush brush = brushObj.AddComponent<Brush>();
            brush._type = type;
            brush.GetComponent<MeshRenderer>().sharedMaterial = DefaultMat;

            Selection.activeGameObject = brushObj;
        }
    }

}
