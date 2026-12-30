using UnityEngine;
using System.Collections.Generic;

// Local CC0 sheet import. Tools/stage_game_art.py verifies source hashes.
public sealed class EchoGrove : MonoBehaviour
{
    readonly List<Object> owned = new();
    readonly List<SpriteRenderer> lights = new();
    readonly List<SpriteRenderer> groveDetails = new(), rooftopDetails = new();
    SpriteRenderer groveFloor, rooftopFloor;
    const float SurfaceY = -3.25f, FloorHeight = 2f;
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
    internal bool Ready => skyline && forest != null && groveFloor && rooftopFloor;
    internal SpriteRenderer FloorFor(bool rooftop) => rooftop ? rooftopFloor : groveFloor;
    internal void SelectStage(bool rooftop)
    {
        if (!Ready) return;
        Rooftop = rooftop;
        foreach (var layer in grove) layer.enabled = !rooftop;
        skyline.enabled = rooftop;
        groveFloor.enabled = !rooftop;
        rooftopFloor.enabled = rooftop;
        foreach (var detail in groveDetails) detail.enabled = !rooftop;
        foreach (var detail in rooftopDetails) detail.enabled = rooftop;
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

    // The title and map preview share the same projected ground as the arena.
    // The floor texture extends beneath the viewport just as its world sprite does.
    internal float MenuGroundFraction(Camera cam)
    {
        if (!Ready || !cam || !cam.orthographic) return .825f;
        return Mathf.Clamp01(1f - cam.WorldToViewportPoint(new Vector3(0, FloorFor(Rooftop).bounds.max.y, 0)).y);
    }

    internal void DrawTitleArena(Rect bounds, float time, Camera cam)
    {
        if (!Ready || Event.current.type != EventType.Repaint) return;
        GUI.BeginGroup(bounds);
        var area = new Rect(0,0,bounds.width,bounds.height);
        if (Rooftop) GUI.DrawTexture(area, skyline.sprite.texture, ScaleMode.ScaleAndCrop);
        else for (int i=0;i<forest.Length;i++)
            GUI.DrawTexture(new Rect(-12+3*i*Mathf.Sin(time*.22f),-12,bounds.width+24,bounds.height+24),
                forest[i].texture,ScaleMode.ScaleAndCrop);
        float ground = bounds.height * MenuGroundFraction(cam);
        float depth = cam && cam.orthographic ? bounds.height*FloorHeight/(2*cam.orthographicSize) : bounds.height*.2f;
        GUI.DrawTexture(new Rect(0,ground,bounds.width,Mathf.Max(depth,bounds.height-ground)),FloorFor(Rooftop).sprite.texture);
        GUI.EndGroup();
    }

    // Original pixel surfaces; their visual geometry is identical, and neither has a collider.
    Sprite FloorArt(bool rooftop)
    {
        const int w=512,h=64;
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false)
            {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        owned.Add(texture);
        var data=new Color32[w*h];
        void Box(int x,int y,int width,int height,Color32 color)
        {
            for(int j=Mathf.Max(0,y);j<Mathf.Min(h,y+height);j++)
                for(int i=Mathf.Max(0,x);i<Mathf.Min(w,x+width);i++) data[j*w+i]=color;
        }
        var rng=new System.Random(rooftop?712:239);
        if(rooftop)
        {
            Color32 dark=new(27,28,50,255), metal=new(66,69,96,255), seam=new(39,42,64,255);
            Box(0,0,w,h,dark);
            Box(0,15,w,36,metal);
            // Steel fascia with recessed seams, bolts and modular vents.
            for(int x=0;x<w;x+=64)
            {
                Box(x+2,18,60,29,new Color32(53,56,82,255));
                Box(x+4,43,56,2,new Color32(92,91,116,255));
                Box(x+6,22,2,2,new Color32(154,154,173,255));
                Box(x+56,22,2,2,new Color32(154,154,173,255));
                if((x/64)%2==1)
                    for(int i=0;i<6;i++) Box(x+20+i*4,25,2,11,seam);
                else Box(x+17,28,30,3,new Color32(61,153,168,255));
            }
            Box(0,51,w,11,new Color32(104,114,134,255));
            Box(0,61,w,3,new Color32(180,202,211,255));
            Box(0,51,w,2,new Color32(30,43,65,255));
            for(int x=0;x<w;x+=32) Box(x,53,1,7,seam);
            for(int x=0;x<w;x+=16) Box(x,55,7,2,new Color32(234,166,95,255));
            Box(0,12,w,3,new Color32(64,128,154,255));
        }
        else
        {
            Color32 earth=new(46,44,39,255), mortar=new(39,48,43,255);
            Box(0,0,w,h,earth);
            // Irregular moss-covered stone path, with darker exposed earth below.
            for(int row=0;row<3;row++)
                for(int x=-18+row*11;x<w;)
                {
                    int width=rng.Next(18,46), y=6+row*15;
                    var stone=new Color32((byte)rng.Next(60,91),(byte)rng.Next(73,104),(byte)rng.Next(65,87),255);
                    Box(x,y,width-2,13,stone);
                    Box(x+2,y+11,width-6,2,new Color32(112,127,98,255));
                    Box(x+3,y,width-5,2,mortar);
                    x+=width;
                }
            Box(0,52,w,12,new Color32(74,104,61,255));
            Box(0,61,w,3,new Color32(125,157,87,255));
            for(int x=0;x<w;)
            {
                int run=rng.Next(3,15);
                Box(x,54-rng.Next(0,4),run,rng.Next(4,9),new Color32(92,130,68,255));
                x+=run+rng.Next(1,5);
            }
            for(int i=0;i<100;i++) Box(rng.Next(w),rng.Next(0,12),rng.Next(1,5),1,new Color32(74,64,44,255));
        }
        texture.SetPixels32(data);
        texture.Apply(false,true);
        var sprite=Sprite.Create(texture,new Rect(0,0,w,h),Vector2.one*.5f,1,0,SpriteMeshType.FullRect);
        sprite.name=rooftop?"Sunset Relay steel deck":"Echo Grove mossstone";
        owned.Add(sprite);
        return sprite;
    }

    // Both previews use the actual stage textures, including the matching surface.
    internal void DrawMapPreview(Rect bounds,bool rooftop)
    {
        if (!Ready || Event.current.type != EventType.Repaint) return;
        GUI.BeginGroup(bounds);
        float floorHeight=bounds.height*(1-MenuGroundFraction(Camera.main));
        var area = new Rect(0,0,bounds.width,bounds.height);
        if (rooftop) GUI.DrawTexture(area,skyline.sprite.texture,ScaleMode.ScaleAndCrop);
        else foreach (var layer in forest) GUI.DrawTexture(area,layer.texture,ScaleMode.ScaleAndCrop);
        GUI.DrawTexture(new Rect(0,bounds.height-floorHeight,bounds.width,floorHeight),FloorFor(rooftop).sprite.texture);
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
        SpriteRenderer MakeFloor(bool rooftop)
        {
            var sprite=FloorArt(rooftop);
            var renderer=Place(sprite,new Vector3(0,SurfaceY-FloorHeight*.5f,0),-19,Color.white);
            renderer.transform.localScale=new Vector3((width+2)/sprite.rect.width,FloorHeight/sprite.rect.height,1);
            return renderer;
        }
        groveFloor=MakeFloor(false);
        rooftopFloor=MakeFloor(true);
        foreach(float side in new[]{-1f,1f})
        {
            float x = side*width*.41f;
            // Timber lanterns distinguish the grove; low industrial edge lights distinguish the roof.
            void GroveBar(float dx,float y,float w,float h,int order,Color c) =>
                groveDetails.Add(Bar(x+dx,y,w,h,order,c));
            void RoofBar(float dx,float y,float w,float h,int order,Color c) =>
                rooftopDetails.Add(Bar(x+dx,y,w,h,order,c));
            Color bark=new Color32(57,39,34,255);
            GroveBar(0,-2.6f,.16f,1.4f,-15,bark);
            GroveBar(0,-1.76f,.43f,.66f,-14,bark);
            GroveBar(0,-1.42f,.66f,.1f,-13,bark);
            GroveBar(0,-1.77f,.04f,.5f,-11,bark);
            var lantern=Bar(x,-1.76f,.31f,.47f,-12,copper);
            groveDetails.Add(lantern); lights.Add(lantern);
            RoofBar(0,-2.94f,.65f,.61f,-15,ink);
            RoofBar(0,-2.68f,.78f,.12f,-14,new Color32(105,120,145,255));
            var lamp=Bar(x,-2.88f,.48f,.19f,-12,new Color32(92,219,244,255));
            rooftopDetails.Add(lamp); lights.Add(lamp);
        }
        SelectStage(false);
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
            if(lamp.enabled) lamp.color = Color.Lerp(Rooftop ? new Color32(92,219,244,255) : new Color32(245,153,72,255),new Color32(255,245,190,255),pulse);
    }
    void OnDestroy()
    {
        AudioSync.OnBeat -= Illuminate;
        foreach(var item in owned) if(item) Destroy(item);
    }
}
