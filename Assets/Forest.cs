using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Forest : MonoBehaviour
{
    readonly List<MeshFilter> trees = new List<MeshFilter>();
    readonly List<Mesh> copies = new List<Mesh>();
    Mesh original;
    Material bark;
    int unique;
    string stats;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        new GameObject("Poskus").AddComponent<Forest>();
    }

    void Start()
    {
        foreach (Camera other in Camera.allCameras) other.enabled = false;
        Camera cam = gameObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(14, 16 / cam.aspect);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(227, 239, 224, 255);
        transform.position = new Vector3(16, 35, -38);
        transform.LookAt(Vector3.up * 2);

        tile = TerrainTile.Create();
        original = Pine();
        bark = new Material(Shader.Find("Forest/Facets"));
        var model = new GameObject("Smreka");
        model.AddComponent<MeshFilter>().sharedMesh = original;
        model.AddComponent<MeshRenderer>().sharedMaterial = bark;
        for (int i = 0; i < 100; i++)
        {
            var tree = Instantiate(model, new Vector3((i % 10 - 4.5f) * 2, 0,
                (i / 10 - 4.5f) * 2), Quaternion.Euler(0, i * 37, 0));
            tree.name = "Smreka " + (i + 1);
            trees.Add(tree.GetComponent<MeshFilter>());
        }
        model.SetActive(false);
        Destroy(model);
        Compare(false);
#if UNITY_EDITOR
        if (!File.Exists(Path.Combine(Application.dataPath, "../docs/unity-1.png")))
            Capture();
#endif
    }

    void Compare(bool separate)
    {
        foreach (var tree in trees) tree.sharedMesh = original;
        foreach (var mesh in copies) Destroy(mesh);
        copies.Clear();
        var ids = new HashSet<int>();
        foreach (var tree in trees)
        {
            if (separate && tree != trees[0])
            {
                var copy = Instantiate(original);
                copies.Add(copy);
                tree.sharedMesh = copy;
            }
            ids.Add(tree.sharedMesh.GetInstanceID());
        }
        unique = ids.Count;
        Debug.Assert(trees.Count == 100 && unique == (separate ? 100 : 1));
        stats = $"Drevesa: {trees.Count}    |    Mreže: {unique}    |    Shranjena oglišča: {unique * original.vertexCount}";
        Debug.Log(stats);
    }

    Mesh tile;
    void LateUpdate()
    {
        float panel = Mathf.Min(Screen.width * .34f, Screen.height * .625f);
        var cam = GetComponent<Camera>();
        cam.orthographicSize = Mathf.Max(11.9f, 15.8f * Screen.height / (Screen.width - panel));
        transform.position = new Vector3(16,35,-38) - transform.up * 1.35f - transform.right * (cam.orthographicSize * panel / Screen.height);
        Graphics.RenderMesh(new RenderParams(bark), tile, 0, Matrix4x4.identity);
    }

    void OnGUI()
    {
        float scale = Mathf.Min(Screen.width * .34f / 300, Screen.height / 480f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        float h = Screen.height / scale;
        Color ink = new Color32(16,49,45,255), lime = new Color32(210,237,126,255);
        Color muted = new Color32(177,205,192,255), line = new Color32(53,84,75,255);
        void Fill(Rect r, Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Text(Rect r,string value,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool bold=false)
        {
            var style=new GUIStyle(GUIStyle.none) {fontSize=size,alignment=align,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
            style.normal.textColor=color;
            GUI.Label(r,value,style);
        }
        Fill(new Rect(0,0,300,h),ink);
        float y=(h-480)/2;
        Text(new Rect(26,y+20,250,22),"RRI    /    UNITY  6",14,lime,TextAnchor.MiddleLeft,true);
        Text(new Rect(24,y+50,270,48),"Gozd smrek",36,Color.white,TextAnchor.MiddleLeft,true);
        Text(new Rect(26,y+100,260,25),unique==1?"Skupna mreža":"Ločene mreže",19,lime);
        void Row(int index,string label,int number)
        {
            float top=y+151+index*53;
            Fill(new Rect(26,top,248,1),line);
            Text(new Rect(26,top,181,53),label,17,muted);
            Text(new Rect(194,top,80,53),number.ToString(),23,Color.white,TextAnchor.MiddleRight,true);
        }
        Row(0,"Drevesa",trees.Count);
        Row(1,"Različne mreže",unique);
        Row(2,"Shranjena oglišča",unique*original.vertexCount);
        Fill(new Rect(26,y+310,248,1),line);
        bool Button(float top,string label,Color bg,Color fg)
        {
            var r=new Rect(26,y+top,248,48);
            Fill(r,r.Contains(Event.current.mousePosition)?Color.Lerp(bg,Color.white,.16f):bg);
            Text(r,label,17,fg,TextAnchor.MiddleCenter,true);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        if(Button(342,unique==1?"Loči mreže":"Deli mrežo",lime,ink)) Compare(unique==1);
        if(Button(400,"Shrani posnetek",line,Color.white)) Capture();
    }

    void Capture()
    {
        string dir = Path.Combine(Application.dataPath, "../docs");
        Directory.CreateDirectory(dir);
        ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"unity-{unique}.png"));
    }

    static Mesh Pine()
    {
        var points = new List<Vector3>();
        var colors = new List<Color32>();
        var indices = new List<int>();
        void Cone(float y, float radius, float height, Color32 color)
        {
            int first = points.Count;
            points.Add(Vector3.up * (y + height));
            colors.Add(color);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4;
                points.Add(new Vector3(radius * Mathf.Cos(angle), y, radius * Mathf.Sin(angle)));
                colors.Add(color);
                indices.AddRange(new[] {first, first + 1 + (i + 1) % 8, first + 1 + i});
            }
        }
        Cone(0, .23f, 1.6f, new Color32(132, 78, 47, 255));
        Cone(.48f, .89f, 1.48f, new Color32(19, 91, 76, 255));
        Cone(1.09f, .71f, 1.31f, new Color32(30, 139, 99, 255));
        Cone(1.68f, .52f, 1.14f, new Color32(105, 178, 103, 255));
        var mesh = new Mesh { name = "Smreka" };
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices, 0);
        return mesh;
    }

    void OnDestroy()
    {
        foreach (var mesh in copies) Destroy(mesh);
        Destroy(tile); Destroy(original);
        Destroy(bark);
    }
}
