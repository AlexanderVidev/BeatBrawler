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
    readonly List<SpriteRenderer> grove = new();
    SpriteRenderer skyline;
    SpriteRenderer heroShadow, rivalShadow;
    GameManager match;

    static void GroundShadow(SpriteRenderer shadow,Fighter subject)
    {
        if(!shadow || !subject) return;
        float height=Mathf.Clamp01((subject.transform.position.y+2.4f)/JumpArc.Apex);
        shadow.transform.position=new Vector3(subject.transform.position.x,-3.24f,0);
        shadow.transform.localScale=new Vector3(Mathf.Lerp(1.1f,.52f,height),.063f,1);
        shadow.color=new Color(.04f,.055f,.11f,Mathf.Lerp(.72f,.23f,height));
    }
    internal bool Rooftop { get; private set; }
    internal bool Ready => skyline && forest != null;
    internal void SelectStage(bool rooftop)
    {
        if (!Ready) return;
        Rooftop = rooftop;
        foreach (var layer in grove) layer.enabled = !rooftop;
        skyline.enabled = rooftop;
    }

    // Original low-resolution skyline. Local RNG leaves match randomness untouched.
    Sprite Sunset()
    {
        const int w=512,h=360;
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);
        owned.Add(texture);
        texture.filterMode=FilterMode.Point;
        texture.wrapMode=TextureWrapMode.Clamp;
        var data=new Color32[w*h];
        void Box(int x,int y,int width,int height,Color32 color)
        {
            for(int j=Mathf.Max(0,y);j<Mathf.Min(h,y+height);j++)
                for(int i=Mathf.Max(0,x);i<Mathf.Min(w,x+width);i++) data[j*w+i]=color;
        }
        var rng=new System.Random(148);
        for(int y=0;y<h;y++)
            Box(0,y,w,1,Color.Lerp(new Color32(255,141,95,255),new Color32(38,26,87,255),
                Mathf.Clamp01((y-143)/155f)));
        for(int i=0;i<90;i++)
            Box(rng.Next(w),rng.Next(224,335),1,1,new Color32(255,202,174,255));
        for(int y=-38;y<=38;y++){
            int r=(int)Mathf.Sqrt(38*38-y*y);
            if(y>0 || (y+40)%6!=0) Box(344-r,211+y,2*r+1,1,new Color32(255,224,141,255));
        }
        for(int i=0;i<24;i++)
            Box(rng.Next(w),rng.Next(181,251),rng.Next(8,58),rng.Next(1,4),new Color32(232,125,133,255));
        var tones=new Color32[]{new Color32(153,83,130,255),new Color32(85,55,110,255),new Color32(38,36,72,255)};
        for(int z=0;z<3;z++)
            for(int x=-8;x<w;){
                int width=rng.Next(10,26)+z*6;
                int roof=rng.Next(145,204)-z*26;
                Box(x,0,width,roof,tones[z]);
                Box(x+3,roof,width/2,4,tones[z]);
                if(rng.Next(3)==0){
                    Box(x+5,roof,1,18,tones[z]);
                    Box(x+5,roof+18,1,2,new Color32(255,111,98,255));
                }
                for(int y=roof-7;y>68;y-=7)
                    for(int a=x+3;a<x+width-3;a+=5)
                        if(rng.Next(6)==0)Box(a,y,2,2,new Color32(234,151,132,255));
                x+=width+rng.Next(1,6);
            }
        texture.SetPixels32(data);
        texture.Apply(false,true);
        var sprite=Sprite.Create(texture,new Rect(0,0,w,h),Vector2.one*.5f,26,0,SpriteMeshType.FullRect);
        sprite.name="Sunset Relay";
        owned.Add(sprite);
        return sprite;
    }

    internal void DrawTitleForest(float time)
    {
        if (forest == null || Event.current.type != EventType.Repaint) return;
        for (int i=0;i<forest.Length;i++)
            GUI.DrawTexture(new Rect(-32+4*i*Mathf.Sin(time*.22f),-90,1024,720),forest[i].texture);
    }

    // Show the selected scenery using the same textures as the actual map.
    internal void DrawMapPreview(Rect bounds)
    {
        if (!Ready || Event.current.type != EventType.Repaint) return;
        GUI.BeginGroup(bounds);
        var area = new Rect(0,0,bounds.width,bounds.height);
        if (Rooftop) GUI.DrawTexture(area,skyline.sprite.texture,ScaleMode.ScaleAndCrop);
        else foreach (var layer in forest) GUI.DrawTexture(area,layer.texture,ScaleMode.ScaleAndCrop);
        GUI.EndGroup();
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
        {
            var plane=Place(layers[i],Vector3.zero,-25+i,Color.white);
            plane.transform.localScale = Vector3.one*scale;
            grove.Add(plane);
        }
        skyline=Place(Sunset(),Vector3.zero,-24,Color.white);
        skyline.transform.localScale=Vector3.one*scale;
        SelectStage(false);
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
        match=GetComponent<GameManager>();
        heroShadow=Bar(0,-3.24f,1,.06f,-10,ink);
        rivalShadow=Bar(0,-3.24f,1,.06f,-10,ink);
        AudioSync.OnBeat += Illuminate;
    }

    void Illuminate() => pulse = PresentationSettings.ReducedEffects ? 0 : 1;
    void Update()
    {
        if(match)
        {
            GroundShadow(heroShadow,match.player);
            GroundShadow(rivalShadow,match.enemy);
        }
        pulse = PresentationSettings.ReducedEffects ? 0 : Mathf.MoveTowards(pulse,0,Time.deltaTime*4);
        foreach(var lamp in lights)
            lamp.color = Color.Lerp(Rooftop ? new Color32(92,219,244,255) : new Color32(245,153,72,255),new Color32(255,245,190,255),pulse);
    }
    void OnDestroy()
    {
        AudioSync.OnBeat -= Illuminate;
        foreach(var item in owned) if(item) Destroy(item);
    }
}
