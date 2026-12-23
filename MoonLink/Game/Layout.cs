using UnityEngine;
using L=UnityEngine.GUILayout;
using O=UnityEngine.GUILayoutOption;
namespace MoonLink {
internal static class G {
    public static O Height(float x)=>L.Height(x);
    public static O Width(float x)=>L.Width(x);
    public static void Label(Texture t,params O[] o)=>L.Label(t,o);
    public static void Label(string t,GUIStyle s,params O[] o)=>L.Label(t,s,o);
    public static void BeginHorizontal(params O[] o)=>L.BeginHorizontal(o);
    public static void BeginHorizontal(GUIStyle s,params O[] o)=>L.BeginHorizontal(s,o);
    public static void EndHorizontal()=>L.EndHorizontal();
    public static void BeginVertical(params O[] o)=>L.BeginVertical(o);
    public static void EndVertical()=>L.EndVertical();
    public static Vector2 BeginScrollView(Vector2 p,params O[] o)=>L.BeginScrollView(p,o);
    public static void EndScrollView()=>L.EndScrollView();
    public static void BeginArea(Rect r)=>L.BeginArea(r);
    public static void EndArea()=>L.EndArea();
    public static void FlexibleSpace()=>L.FlexibleSpace();
    public static void Space(float v)=>L.Space(v);
    public static bool Button(string t,GUIStyle s,params O[] o)=>L.Button(t,s,o);
    public static bool Button(Texture t,params O[] o)=>L.Button(t,o);
    public static bool Button(string t,params O[] o)=>L.Button(t,o);
    public static float HorizontalSlider(float x,int a,int b,params O[] o)=>L.HorizontalSlider(x,a,b,o);
    public static string TextField(string t,int n,params O[] o)=>L.TextField(t,n,o);
    public static int Toolbar(int n,string[] opts,params O[] o)=>L.Toolbar(n,opts,o);
    public static bool Toggle(bool b,string t,GUIStyle s,params O[] o)=>L.Toggle(b,t,s,o);
}
}
