using UnityEngine;
using System.Collections.Generic;

// Local CC0 sheet import. Tools/stage_echo.py verifies source hashes.
public sealed class EchoGrove : MonoBehaviour
{
    readonly List<Object> owned = new();
    readonly List<SpriteRenderer> lights = new();
    float pulse;

    public Sprite[] LoadFrames(string key, float pixels, int ground)
    {
        var file = Resources.Load<TextAsset>("EchoGrove/" + key);
        if (!file) return null;
        var tex = new Texture2D(2,2,TextureFormat.RGBA32,false);
        owned.Add(tex);
        if (!tex.LoadImage(file.bytes,true)) return null;
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        int cell = ground == 0 ? tex.width : tex.height;
        var frames = new Sprite[tex.width/cell];
        for (int i=0;i<frames.Length;i++)
        {
            var pivot = new Vector2(.5f,ground == 0 ? .5f : 1f-ground/(float)cell);
            frames[i] = Sprite.Create(tex,new Rect(i*cell,0,cell,tex.height),pivot,pixels,0,SpriteMeshType.FullRect);
            frames[i].name = key + "_" + i;
            owned.Add(frames[i]);
        }
        return frames;
    }

    SpriteRenderer Place(Sprite sprite, Vector3 position, int order, Color color)
    {
        var obj = new GameObject(sprite.name);
        obj.transform.SetParent(transform,false);
        obj.transform.position = position;
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Characters";
        renderer.sortingOrder = order;
        renderer.sprite = sprite;
        renderer.color = color;
        return renderer;
    }

    Sprite[] forest;

    internal void DrawTitleForest(float time)
    {
        if (forest == null || Event.current.type != EventType.Repaint) return;
        for (int i=0;i<forest.Length;i++)
            GUI.DrawTexture(new Rect(-32+4*i*Mathf.Sin(time*.22f),-90,1024,720),forest[i].texture);
    }

    public void Build(Camera cam)
    {
        if (!cam || !cam.orthographic) return;
        var layers = new Sprite[5];
        for (int i=0;i<5;i++)
        {
            var frames = LoadFrames("Forest"+(i+1),26,0);
            if (frames == null) return;
            layers[i] = frames[0];
        }
        // The timing lane and outcome tags replace the old prototype indicators.
        foreach (var legacy in new[] { "BeatIndicator", "PlayerFacingMarker", "EnemyFacingMarker", "DamageCanvas" })
        {
            var obj = GameObject.Find(legacy);
            if (obj) obj.SetActive(false);
        }
        forest = layers;
        float width = 2*cam.orthographicSize*cam.aspect;
        float scale = Mathf.Max(width/512,2*cam.orthographicSize/360)*26;
        for (int i=0;i<5;i++)
            Place(layers[i],Vector3.zero,-25+i,Color.white).transform.localScale = Vector3.one*scale;
        var pixel = Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),Vector2.one*.5f,1);
        pixel.name = "Stone";
        owned.Add(pixel);
        SpriteRenderer Bar(float x,float y,float w,float h,int order,Color c)
        {
            var r = Place(pixel,new Vector3(x,y,0),order,c);
            r.transform.localScale = new Vector3(w,h,1);
            return r;
        }
        Color ink = new Color32(16,24,39,255);
        Color copper = new Color32(245,179,107,255);
        Bar(0,-4.25f,width+2,2,-19,ink);
        Bar(0,-3.46f,width+2,.4f,-18,new Color32(66,86,103,255));
        Bar(0,-3.26f,width+2,.05f,-17,new Color32(147,176,174,255));
        for(int i=-12;i<=12;i++)
        {
            Bar(i*1.24f,-3.48f,.038f,.38f,-16,ink);
            Bar(i*1.24f+.61f,-3.88f,1.19f,.36f,-16,new Color32(38,56,78,255));
            Bar(i*1.24f,-4.26f,1.18f,.29f,-16,new Color32(26,40,59,255));
        }
        foreach(float side in new[]{-1f,1f})
        {
            float x = side*width*.41f;
            Bar(x,-2.6f,.12f,1.4f,-15,ink);
            Bar(x,-1.76f,.43f,.66f,-14,ink);
            Bar(x,-1.42f,.66f,.1f,-13,ink);
            lights.Add(Bar(x,-1.76f,.31f,.47f,-12,copper));
            Bar(x,-1.77f,.04f,.5f,-11,ink);
        }
        AudioSync.OnBeat += Illuminate;
    }

    void Illuminate() => pulse = PresentationSettings.ReducedEffects ? 0 : 1;
    void Update()
    {
        pulse = PresentationSettings.ReducedEffects ? 0 : Mathf.MoveTowards(pulse,0,Time.deltaTime*4);
        foreach(var lamp in lights)
            lamp.color = Color.Lerp(new Color32(245,153,72,255),new Color32(255,245,190,255),pulse);
    }
    void OnDestroy()
    {
        AudioSync.OnBeat -= Illuminate;
        foreach(var item in owned) if(item) Destroy(item);
    }
}
