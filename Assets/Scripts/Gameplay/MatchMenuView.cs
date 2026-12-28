using UnityEngine;
using System.Collections.Generic;

// Draws the presentation over the original scene panels without changing their
// lifecycle or serialized callbacks. Only installed in the full Main scene.
public sealed class MatchMenuView : MonoBehaviour
{
    private GameManager match;
    private bool showGuide;
    private GUIStyle title, heading, body, small, button;
    private readonly List<(CanvasGroup group, float alpha, bool interactable, bool blocks)> legacy = new();
    private readonly List<(CanvasGroup group, float alpha)> healthGroups = new();
    private readonly Dictionary<SongChoice,string> trackTempos = new();
    private static readonly Color Ink = new Color32(16,24,39,255);
    private static readonly Color Panel = new Color32(26,41,57,255);
    private static readonly Color Mint = new Color32(105,255,220,255);
    private static readonly Color Gold = new Color32(245,179,107,255);

    internal void Bind(GameManager owner)
    {
        match = owner;
        foreach(var root in new[] { match.startMenuPanel, match.songMenuPanel,
            match.songPromptPanel, match.victoryPanel })
        {
            if (!root) continue;
            var group = root.GetComponent<CanvasGroup>();
            if (!group) group = root.AddComponent<CanvasGroup>();
            legacy.Add((group,group.alpha,group.interactable,group.blocksRaycasts));
            group.alpha = 0;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
        foreach (var hud in Object.FindObjectsByType<HealthBarUI>(FindObjectsInactive.Include))
        {
            if (hud.targetHealth != match.player.health && hud.targetHealth != match.enemy.health) continue;
            var group = hud.GetComponent<CanvasGroup>();
            if (!group) group = hud.gameObject.AddComponent<CanvasGroup>();
            healthGroups.Add((group,group.alpha));
        }
        foreach (var track in match.songLibrary)
        {
            if (track == null || !track.beatMapJson) continue;
            try
            {
                var data=JsonUtility.FromJson<SongData>(track.beatMapJson.text);
                if (data != null) trackTempos[track]=Mathf.RoundToInt(data.bpm)+" BPM";
            }
            catch(System.ArgumentException) { }
        }
    }

    private void LateUpdate()
    {
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = match.MenuVisible ? 0 : previous.alpha;
    }

    private void OnDestroy()
    {
        // Restore the existing UI if this presentation is removed independently.
        foreach (var previous in legacy)
            if(previous.group) { previous.group.alpha = previous.alpha; previous.group.interactable = previous.interactable; previous.group.blocksRaycasts = previous.blocks; }
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = previous.alpha;
    }

    static bool Visible(GameObject panel) => panel && panel.activeInHierarchy;

    private void Styles()
    {
        if (title != null) return;
        title = new GUIStyle(GUI.skin.label){fontSize=55,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        heading = new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        body = new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,alignment=TextAnchor.MiddleLeft};
        small = new GUIStyle(body){fontSize=14};
        button = new GUIStyle(GUI.skin.button){fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
    }

    static void Fill(Rect rect, Color color)
    {
        var saved = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color = saved;
    }

    static void Label(Rect rect,string text,GUIStyle style,Color color)
    {
        style.normal.textColor=color;
        GUI.Label(rect,text,style);
    }

    bool Button(Rect rect,string text,bool primary=false)
    {
        var before=GUI.backgroundColor;
        GUI.backgroundColor=primary ? new Color32(64,192,154,255) : new Color32(80,104,129,255);
        bool clicked=GUI.Button(rect,text,button);
        GUI.backgroundColor=before;
        return clicked;
    }

    void OnGUI()
    {
        if(!match || !(Visible(match.startMenuPanel) || Visible(match.songMenuPanel) ||
            Visible(match.songPromptPanel) || Visible(match.victoryPanel))) return;
        Styles();
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        var before=GUI.matrix;
        int depth=GUI.depth;
        GUI.depth=-80;
        Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.025f,.045f,.07f,.72f));
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)*.5f,
            (Screen.height-540*scale)*.5f,0),Quaternion.identity,new Vector3(scale,scale,1));
        try
        {
            if(Visible(match.victoryPanel) || Visible(match.songPromptPanel)) DrawResult();
            else if(Visible(match.songMenuPanel)) DrawTracks();
            else DrawTitle();
        }
        finally { GUI.matrix=before; GUI.depth=depth; }
    }

    void DrawTitle()
    {
        Fill(new Rect(54,56,852,428),Ink);
        Fill(new Rect(54,56,4,428),Gold);
        if(showGuide) { DrawGuide(); return; }
        Label(new Rect(84,88,760,70),"BEAT BRAWLER",title,Color.white);
        Label(new Rect(87,164,730,42),"Rhythm combat in Echo Grove",heading,Mint);
        Label(new Rect(87,221,620,55),"Strike on the beat, read your rival's windup, and time your guard to take no damage.",body,Color.white);
        if(Button(new Rect(90,318,300,54),"PLAY",true)) match.OnClickStartGame();
        if(Button(new Rect(410,318,220,54),"HOW TO PLAY")) showGuide=true;
        if(Button(new Rect(650,318,158,54),"EXIT")) match.QuitToDesktop();
        Label(new Rect(90,402,735,34),"A / D or arrows: move     J: strike     K: guard     Esc: pause",small,new Color32(178,199,214,255));
    }

    void DrawGuide()
    {
        Label(new Rect(85,73,760,46),"HOW TO PLAY",heading,Color.white);
        GuideRow(131,"MOVE","A / D or left / right arrows. Get close enough to land a strike.");
        GuideRow(190,"STRIKE","Tap J when the markers enter the green beat window. The strike lands on the beat.");
        GuideRow(249,"GUARD","Hold K during incoming attacks. A normal guard reduces 10 damage to 2.");
        GuideRow(308,"PERFECT BLOCK","Release K, then tap it again in the gold window just before impact to take zero damage.");
        GuideRow(367,"COUNTER","After the rival swings, use its recovery window. Release K before pressing J.");
        if(Button(new Rect(85,438,180,34),"BACK")) showGuide=false;
        if(Button(new Rect(638,438,235,34),"CHOOSE TRACK",true))
        { showGuide=false; match.OnClickStartGame(); }
    }

    void GuideRow(float y,string label,string description)
    {
        Fill(new Rect(84,y,792,50),Panel);
        Label(new Rect(99,y,200,50),label,body,Mint);
        Label(new Rect(304,y,555,50),description,body,Color.white);
    }

    void DrawTracks()
    {
        Fill(new Rect(54,36,852,468),Ink);
        Fill(new Rect(54,36,4,468),Gold);
        Label(new Rect(84,49,700,45),"CHOOSE YOUR FIGHT",heading,Color.white);
        Label(new Rect(84,97,760,24),"DIFFICULTY",small,Mint);
        var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
        var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
        for(int i=0;i<3;i++)
        {
            var difficulty=(OpponentDifficulty)i;
            if(Button(new Rect(84+264*i,124,252,42),difficulty.ToString().ToUpperInvariant(),selected==difficulty))
                match.SelectDifficulty(difficulty);
        }
        string details=selected==OpponentDifficulty.Easy ? "Rival leaves longer recovery and never attempts perfect guards." :
            selected==OpponentDifficulty.Hard ? "Rival attacks more often and tries more precise guards." :
            "Rival has balanced pacing and occasional precise guards.";
        Label(new Rect(84,169,790,30),details,small,Color.white);
        Label(new Rect(84,211,760,24),"TRACK  /  BEATMAP TEMPO",small,Mint);
        int count=match.songLibrary?.Count ?? 0;
        for(int i=0;i<count && i<3;i++)
        {
            SongChoice track=match.songLibrary[i];
            if(track==null) continue;
            float y=239+i*65;
            Fill(new Rect(84,y,792,56),Panel);
            trackTempos.TryGetValue(track,out string bpm);
            Label(new Rect(99,y,415,56),track.songName,body,Color.white);
            Label(new Rect(528,y,128,56),bpm,body,Gold);
            if(Button(new Rect(676,y+8,185,40),"FIGHT",true)) { match.LaunchTrack(track); return; }
        }
        if(Button(new Rect(84,452,180,35),"BACK")) match.ReturnToTitle();
        Label(new Rect(305,452,550,35),"Choose a track to start the round.",small,new Color32(178,199,214,255));
    }

    void DrawResult()
    {
        Fill(new Rect(155,90,650,360),Ink);
        Fill(new Rect(155,90,650,3),Gold);
        string result=match.victoryText ? match.victoryText.text.Replace("\n","  /  ") : "Round complete";
        Label(new Rect(185,120,590,65),result,heading,Mint);
        string scores=$"PLAYER   {match.player.health.currentHealth} HP      /      RIVAL   {match.enemy.health.currentHealth} HP";
        Label(new Rect(185,197,590,48),scores,body,Color.white);
        if(Button(new Rect(185,267,590,48),"REMATCH",true)) match.ResetFight();
        if(Button(new Rect(185,338,290,48),"CHANGE TRACK")) match.ReturnToTrackSelection();
        if(Button(new Rect(485,338,290,48),"TITLE")) match.ReturnToTitle();
    }
}
