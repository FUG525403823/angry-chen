using Ac.Core;
using Ac.View;
using UnityEngine;

namespace Ac.Tests
{
    public static class ModelGeometrySuite
    {
        public static void Register()
        {
            SelfTest.Add("models.weapon_surface", ChecksWeaponSurface);
            SelfTest.Add("models.round_surfaces", ChecksRoundSurfaces);
            SelfTest.Add("models.weapon_muzzle_attachment", ChecksMuzzleAttachment);
            SelfTest.Add("models.emblem_surface_attachment", ChecksEmblemSurfaceAttachment);
        }

        private static void ChecksWeaponSurface()
        {
            for (var slot = 0; slot < WeaponMesh.SlotCount; slot++)
            {
                var body = WeaponMesh.BuildBody(slot);
                var accent = WeaponMesh.BuildAccent(slot);
                try
                {
                    CheckSurface(body);
                    CheckSurface(accent);
                    SelfTest.True(body.vertexCount + accent.vertexCount <= 1536,
                        "weapon vertex budget", slot.ToString());
                    SelfTest.True((body.triangles.Length + accent.triangles.Length) / 3 <= 768,
                        "weapon triangle budget", slot.ToString());
                }
                finally { Object.DestroyImmediate(body); Object.DestroyImmediate(accent); }
            }
        }

        private static void CheckSurface(Mesh mesh)
        {
            var vertices = mesh.vertices;
            var normals = mesh.normals;
            var triangles = mesh.triangles;
            SelfTest.Equal(vertices.Length, normals.Length);
            SelfTest.Equal(vertices.Length, mesh.colors32.Length);
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var a = triangles[i]; var b = triangles[i + 1]; var c = triangles[i + 2];
                var cross = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
                SelfTest.True(cross.sqrMagnitude > 1e-16f, "nondegenerate weapon surface", mesh.name);
                var normal = cross / Mathf.Sqrt(cross.sqrMagnitude);
                // Flat panels and bevels must retain their own normals, including at shared corners.
                SelfTest.True(Vector3.Dot(normal, normals[a]) > .98f &&
                    Vector3.Dot(normal, normals[b]) > .98f && Vector3.Dot(normal, normals[c]) > .98f,
                    "hard weapon edges must retain face normals and outward winding",
                    mesh.name + " triangle=" + i / 3 + " area2=" + cross.magnitude + " normal=" + normals[a]);
            }
        }

        private static void ChecksRoundSurfaces()
        {
            var b = new ModelMeshBuilder();
            var turn = Quaternion.Euler(24, 17, -54);
            var color = new Color32(103, 80, 56, 234);
            var radii = new Vector3(.37f, .12f, .043f);
            var origin = new Vector3(-2, .5f, 1);
            b.Ellipsoid(origin, radii, turn, color, 16, 9);
            b.Frustum(Vector3.zero, Vector3.up, .04f, .13f, color, 12);
            b.Frustum(Vector3.zero, Vector3.back, 0, .07f, color, 12);
            b.FilletBox(Vector3.right, new Vector3(.06f, .013f, .17f), .01f, color, turn);
            b.Sweep(12, 8, t => new Vector3(Mathf.Sin(t), t, Mathf.Cos(t)),
                t => .085f - .06f * t, i => i < 5 ? color : new Color32(82, 140, 15, 234));
            b.Sweep(16, 8, t => Quaternion.AngleAxis(t * 360, Vector3.forward) * Vector3.up,
                t => .1f, i => color, true);
            var mesh = b.Finish("round forms");
            try {
                var v = mesh.vertices;
                var n = mesh.normals;
                var t = mesh.triangles;
                var colors = mesh.colors32;
                const int oval = 2 + 8 * 16;
                SelfTest.Equal(oval + 2 + 4 * 12 + 1 + 3 * 12 + 48 + 14 * 8 + 18 + 17 * 8, v.Length);
                for (int i = 0; i < 8; i++) {
                    int originIndex = v.Length - 17 * 8 + i;
                    SelfTest.True(v[originIndex].Equals(v[v.Length - 8 + i]), "closed seam position");
                    SelfTest.True(n[originIndex].Equals(n[v.Length - 8 + i]), "closed seam normal");
                }
                SelfTest.Equal(v.Length, n.Length);
                SelfTest.Equal(v.Length, colors.Length);
                SelfTest.Equal((2 * 8 * 16 + 4 * 12 + 2 * 12 + 92 + 13 * 16 + 16 * 16) * 3, t.Length);
                for (int i = 0; i < v.Length; ++i) {
                    SelfTest.True(Mathf.Abs(n[i].magnitude - 1) < .00001f, "unit normal on a round surface");
                    SelfTest.Equal((int)color.a, (int)colors[i].a);
                    if (i >= oval) continue;
                    Vector3 q = Quaternion.Inverse(turn) * (v[i] - origin);
                    for (int j = 0; j < 3; ++j) q[j] /= radii[j] * radii[j];
                    SelfTest.True(Vector3.Dot(n[i], turn * q.normalized) > .99999f, "tilted ellipsoid gradient");
                }
                for (int i = 0; i < t.Length; i += 3) {
                    int j = t[i], k = t[i + 1], m = t[i + 2];
                    var cross = Vector3.Cross(v[k] - v[j], v[m] - v[j]);
                    SelfTest.True(Vector3.Dot(cross,n[j]) > 0 && Vector3.Dot(cross,n[k]) > 0 &&
                        Vector3.Dot(cross,n[m]) > 0, "round surface winding", (i / 3).ToString());
                }
            }
            finally { Object.DestroyImmediate(mesh); }
        }

        private static void ChecksMuzzleAttachment()
        {
            for (var slot = 0; slot < WeaponMesh.SlotCount; slot++)
            {
                var mesh = WeaponMesh.BuildAccent(slot);
                try
                {
                    SelfTest.True(Mathf.Abs(mesh.bounds.max.z - WeaponMesh.MuzzleLocal.z) < .0001f,
                        "barrel ends at the shared muzzle flash anchor", slot.ToString());
                    var muzzle = WeaponMesh.MuzzleLocal;
                    SelfTest.True(mesh.bounds.min.x < muzzle.x && mesh.bounds.max.x > muzzle.x &&
                        mesh.bounds.min.y < muzzle.y && mesh.bounds.max.y > muzzle.y,
                        "muzzle lies inside the barrel cross section", slot.ToString());
                }
                finally { Object.DestroyImmediate(mesh); }
            }
        }

        private static void ChecksEmblemSurfaceAttachment()
        {
            var inward = -(Quaternion.Euler(-55f, 0, 0) * Vector3.forward);
            for (var k = 0; k < SheepMesh.FormCount; k++)
            {
                var kind = (SheepKind)k;
                var mesh = SheepMesh.Build(kind);
                try
                {
                    var origin = SheepMesh.EmblemAnchor(kind);
                    var vertices = mesh.vertices; var triangles = mesh.triangles;
                    var nearest = float.PositiveInfinity;
                    for (var i = 0; i < triangles.Length; i += 3)
                    {
                        var a = vertices[triangles[i]];
                        var edge1 = vertices[triangles[i + 1]] - a;
                        var edge2 = vertices[triangles[i + 2]] - a;
                        var cross = Vector3.Cross(inward, edge2);
                        var determinant = Vector3.Dot(edge1, cross);
                        if (Mathf.Abs(determinant) < 1e-8f) continue;
                        var offset = origin - a;
                        var u = Vector3.Dot(offset, cross) / determinant;
                        if (u < 0 || u > 1) continue;
                        var q = Vector3.Cross(offset, edge1);
                        var v = Vector3.Dot(inward, q) / determinant;
                        if (v < 0 || u + v > 1) continue;
                        var distance = Vector3.Dot(edge2, q) / determinant;
                        if (distance >= 0) nearest = Mathf.Min(nearest, distance);
                    }
                    var worldGap = nearest * SheepMesh.FormScale(kind);
                    SelfTest.True(worldGap < .015f, "emblem rests within 1.5cm of the forehead",
                        kind + " gap=" + worldGap);
                }
                finally { Object.DestroyImmediate(mesh); }
            }
        }
    }
}
