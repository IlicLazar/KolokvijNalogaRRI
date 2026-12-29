using UnityEngine;
using System.Collections.Generic;

// Dekoracija je ločena od mrež, ki jih merimo pri smrekah.
static class TerrainTile
{
    public static Mesh Create()
    {
        var p = new List<Vector3>();
        var c = new List<Color32>();
        var t = new List<int>();
        void Triangle(Vector3 a, Vector3 b, Vector3 d, Color32 color)
        {
            int i = p.Count;
            p.Add(a); p.Add(b); p.Add(d);
            c.Add(color); c.Add(color); c.Add(color);
            t.Add(i); t.Add(i+1); t.Add(i+2);
        }
        Vector3 Corner(int i, float y, float r)
            => new Vector3(i % 4 < 2 ? -r : r, y, (i+1) % 4 < 2 ? -r : r);
        void Rim(float top, float bottom, float radius, float end, Color32 tint)
        {
            for(int i=0;i<4;i++)
            {
                var a=Corner(i,top,radius);
                var b=Corner(i+1,top,radius);
                var d=Corner(i,bottom,end);
                var e=Corner(i+1,bottom,end);
                Triangle(a,d,b,tint);
                Triangle(d,e,b,tint);
            }
        }
        Rim(0,-.26f,10.55f,10.55f,new Color32(129,157,75,255));
        Rim(-.26f,-.85f,10.55f,10.55f,new Color32(159,108,71,255));
        Rim(-.85f,-1.12f,10.55f,10.3f,new Color32(106,77,56,255));
        for(int i=0;i<4;i++)
            Triangle(Vector3.zero,Corner(i,0,10.55f),Corner(i+1,0,10.55f),new Color32(185,205,115,255));
        var mesh = new Mesh {name="Podlaga"};
        mesh.SetVertices(p);
        mesh.SetColors(c);
        mesh.SetTriangles(t,0);
        return mesh;
    }
}
