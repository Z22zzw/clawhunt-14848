using UnityEngine;
using Dust;
public sealed class DesertHost:MonoBehaviour, Screen2 {
 ControlRoom g=new ControlRoom();
 double time;
 GUIStyle style;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Init(){if(!FindObjectOfType<DesertHost>())new GameObject("Relay").AddComponent<DesertHost>();}
 void Awake(){
   if(!Camera.main){var cam=new GameObject("Stage Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;}
   Application.targetFrameRate=120;
 }
 readonly PadBuffer pending=new PadBuffer();
 bool proof;
 void Start(){
    proof=!Application.isEditor&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-relaySmoke")>=0;
    if(proof){Application.runInBackground=true;StartCoroutine(Proof());}
 }
 bool Expect(bool ok,string message){
    Debug.Log((ok?"RELAY OK ":"RELAY FAIL ")+message);
    if(!ok)Application.Quit(2);
    return ok;
 }
 System.Collections.IEnumerator Proof(){
    yield return null;
    yield return new WaitForEndOfFrame();AuditFrame.Save("menu");
    g.Next(new Pad{Enter=true});g.Next(new Pad{Right=true});
    if(!Expect(g.Started&&g.X>186,"start and movement"))yield break;
    g.Next(new Pad{Pause=true});int before=g.Tick;
    for(int i=0;i<80;i++)g.Next(new Pad{Punch=true});
    if(!Expect(g.Tick==before&&g.Pause,"pause"))yield break;
    yield return new WaitForEndOfFrame();AuditFrame.Save("pause");
    g.Next(new Pad{Pause=true});g.Next(new Pad{Reset=true});
    bool[] frames=new bool[3];int high=0,low=0;
    for(int i=0;i<5500&&!g.Over;i++){
        var key=g.Demo();
        if(key.Low) high++;if(key.Jump)low++;
        g.Next(key);
        yield return new WaitForEndOfFrame();
        if(!frames[g.Wave]&&g.Wind==10){
           frames[g.Wave]=true;AuditFrame.Save("guard-"+(g.Wave+1));
        }
    }
    AuditFrame.Save("results");
    if(!Expect(g.Win&&g.Links==3&&g.Hits>0&&high>0&&low>0&&frames[0]&&frames[1]&&frames[2],
        "three guards, ticks="+g.Tick+" health="+g.Health+" hits="+g.Hits+" pressure="+g.Pressure+" lows="+low+" highs="+high))yield break;
    g.Next(new Pad{Reset=true});if(!Expect(!g.Over&&g.Health==100&&g.Links==0,"replay reset"))yield break;
    g.Pressure=99;g.Tick=44;g.Next(new Pad());
    if(!Expect(g.Over&&!g.Win,"pressure failure"))yield break;
    g.Next(new Pad{Reset=true});g.Tick=5399;g.Next(new Pad());
    if(!Expect(g.Over&&!g.Win,"timeout failure"))yield break;
    Debug.Log("RELAY PLAYER PASS");Application.Quit(0);
 }
 void Update(){
    if(proof)return;
    var b=new Pad{Left=Input.GetKey(KeyCode.A),Right=Input.GetKey(KeyCode.D),Jump=Input.GetKey(KeyCode.W),Low=Input.GetKey(KeyCode.S),Punch=Input.GetKey(KeyCode.J),Dash=Input.GetKey(KeyCode.K),Pause=Input.GetKey(KeyCode.P),Reset=Input.GetKey(KeyCode.R),Enter=Input.GetKey(KeyCode.Return)};
    pending.Collect(new Pad{Left=Input.GetKeyDown(KeyCode.A),Right=Input.GetKeyDown(KeyCode.D),Jump=Input.GetKeyDown(KeyCode.W),Low=Input.GetKeyDown(KeyCode.S),Punch=Input.GetKeyDown(KeyCode.J),Dash=Input.GetKeyDown(KeyCode.K),Pause=Input.GetKeyDown(KeyCode.P),Reset=Input.GetKeyDown(KeyCode.R),Enter=Input.GetKeyDown(KeyCode.Return)});
    time+=Mathf.Min(.1f,Time.unscaledDeltaTime)*60;
    while(time>=1){pending.Step(g,b);time--;}
 }
 void OnApplicationFocus(bool f){if(!f)pending.Clear();if(!proof&&!f&&g.Started&&!g.Over)g.Pause=true;}
 Color32 C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
 const int W=960,H=540;
 struct Label { public int x,y,size,col;public string value; }
 readonly Label[] labels=new Label[64];
 int count;
 Color32[] pixels,sky;
 Texture2D frame;
 float lastX,lastY;int lastTick=-1;
 bool moved,enemyMoved;
 // Clip in integer stage space, then upscale the entire color buffer once.
 public void Box(int x,int y,int w,int h,int col){
    int l=Mathf.Max(0,x),top=Mathf.Max(0,y),r=Mathf.Min(W,x+w),bottom=Mathf.Min(H,y+h);
    if(l>=r||top>=bottom)return;
    var color=C(col);
    for(int row=top;row<bottom;row++){
       int at=(H-1-row)*W,stop=at+r;
       for(int i=at+l;i<stop;i++)pixels[i]=color;
    }
 }
 public void Text(int x,int y,int size,int col,string value){
    labels[count++]=new Label{x=x,y=y,size=size,col=col,value=value};
 }
 void OnDestroy(){if(frame!=null)Destroy(frame);}
 void OnGUI(){
    if(Event.current.type!=EventType.Repaint)return;
    if(frame==null){
       style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false,padding=new RectOffset(0,0,0,0)};
       frame=new Texture2D(W,H,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
       pixels=new Color32[W*H];Art.Backdrop(this);sky=(Color32[])pixels.Clone();
    }
    if(lastTick!=g.Tick){
       moved=lastTick>=0&&Mathf.Abs(g.X-lastX)>0.01f;
       enemyMoved=lastTick>=0&&Mathf.Abs(g.Y-lastY)>0.01f;
       lastX=g.X;lastY=g.Y;lastTick=g.Tick;
    }
    System.Array.Copy(sky,pixels,sky.Length);
    count=0;Art.Foreground(g,this,moved,enemyMoved);
    frame.SetPixels32(pixels);frame.Apply(false,false);
    float k=Mathf.Min(Screen.width/(float)W,Screen.height/(float)H);
    int dx=Mathf.RoundToInt((Screen.width-k*W)*.5f),dy=Mathf.RoundToInt((Screen.height-k*H)*.5f);
    var tint=GUI.color;GUI.color=Color.white;
    GUI.DrawTexture(new Rect(dx,dy,Mathf.RoundToInt(k*W),Mathf.RoundToInt(k*H)),frame,ScaleMode.StretchToFill,false);
    for(int i=0;i<count;i++){
       var a=labels[i];style.fontSize=Mathf.Max(1,Mathf.RoundToInt(a.size*k));
       style.normal.textColor=C(a.col);
       GUI.Label(new Rect(dx+Mathf.RoundToInt(a.x*k),dy+Mathf.RoundToInt(a.y*k),(W-a.x)*k,(a.size+12)*k),a.value,style);
    }
    GUI.color=tint;
 }
}

