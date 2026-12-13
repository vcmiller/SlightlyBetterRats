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

using System.Collections.Generic;
using UnityEngine;

namespace SBR {
    public class Vertex {
        public Vector3 Position { get; }

        public Vertex(Vector3 position) {
            Position = position;
        }
    }

    public class Face {
        public IReadOnlyList<int> Vertices => _vertices;

        private readonly List<int> _vertices;

        public Face(IEnumerable<int> vertices) {
            _vertices = new List<int>(vertices);
        }

        public Vector3 GetNormal(FreeformMesh mesh) {
            if (_vertices == null || _vertices.Count < 3) {
                return Vector3.zero;
            }

            Vector3 normal = Vector3.zero;

            for (int i = 0; i < _vertices.Count; i++) {
                int j = (i + 1) % _vertices.Count;

                Vector3 v1 = mesh.Vertices[_vertices[i]].Position;
                Vector3 v2 = mesh.Vertices[_vertices[j]].Position;

                normal.x += (v1.y - v2.y) * (v1.z + v2.z);
                normal.y += (v1.z - v2.z) * (v1.x + v2.x);
                normal.z += (v1.x - v2.x) * (v1.y + v2.y);
            }

            return normal.normalized;
        }

        public override bool Equals(object obj) {
            if (obj is not Face f) {
                return false;
            }

            int s = f._vertices.IndexOf(_vertices[0]);

            if (_vertices.Count != f._vertices.Count || s < 0) {
                return false;
            }

            bool fwd = true, rev = true;
            for (int i = 0; i < _vertices.Count; i++) {
                fwd &= _vertices[i] == f._vertices[(s + i) % f._vertices.Count];
                rev &= _vertices[i] == f._vertices[(s - i + f._vertices.Count) % f._vertices.Count];
            }

            return fwd || rev;
        }

        public override int GetHashCode() {
            int code = 0;

            foreach (int i in _vertices) {
                code ^= i.GetHashCode();
            }

            return code;
        }
    }

    public class FreeformMesh {
        public IReadOnlyList<Face> Faces => _faces;
        public IReadOnlyList<Vertex> Vertices => _vertices;

        private readonly List<Face> _faces = new();
        private readonly List<Vertex> _vertices = new();

        public void Clear() {
            _faces.Clear();
            _vertices.Clear();
        }

        public int AddVertex(Vector3 vertex) {
            _vertices.Add(new Vertex(vertex));
            return Vertices.Count - 1;
        }

        public void AddFace(params int[] verts) {
            AddFace((IEnumerable<int>) verts);
        }

        public void AddFace(IEnumerable<int> verts) {
            Face newFace = new(verts);

            if (!_faces.Contains(newFace)) {
                _faces.Add(newFace);
            }
        }

        public void GetMeshData(List<Vector3> vertexList, List<Vector2> uvList, List<int> indexList,
                                Vector3 textureWorldScale, Vector2 textureLocalScale) {
            foreach (Face face in Faces) {
                Vector3 normal = face.GetNormal(this);

                float nx = Mathf.Abs(normal.x);
                float ny = Mathf.Abs(normal.y);
                float nz = Mathf.Abs(normal.z);

                int projMode;
                Vector2 mult = new(1, 1);

                if (nx >= ny && nx >= nz) {
                    projMode = 0;
                    mult.x = Mathf.Sign(normal.x);
                } else if (ny >= nx && ny >= nz) {
                    projMode = 1;
                    mult.y = Mathf.Sign(normal.y);
                } else {
                    projMode = 2;
                    mult.x = -Mathf.Sign(normal.z);
                }

                mult.Scale(textureLocalScale);

                int startIndex = vertexList.Count;

                foreach (int index in face.Vertices) {
                    Vector3 vertex = Vertices[index].Position;

                    vertexList.Add(vertex);

                    Vector3 vMul = vertex;
                    vMul.Scale(textureWorldScale);

                    if (projMode == 0) {
                        uvList.Add(new Vector2(vMul.z * mult.x, vMul.y * mult.y));
                    } else if (projMode == 1) {
                        uvList.Add(new Vector2(vMul.x * mult.x, vMul.z * mult.y));
                    } else {
                        uvList.Add(new Vector2(vMul.x * mult.x, vMul.y * mult.y));
                    }
                }

                for (int i = 1; i < face.Vertices.Count - 1; i++) {
                    indexList.Add(startIndex);
                    indexList.Add(startIndex + i);
                    indexList.Add(startIndex + i + 1);
                }
            }
        }
    }
}
