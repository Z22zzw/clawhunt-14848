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
 void Update(){
    var b=new Pad{Left=Input.GetKey(KeyCode.A),Right=Input.GetKey(KeyCode.D),Jump=Input.GetKey(KeyCode.W),Low=Input.GetKey(KeyCode.S),Punch=Input.GetKey(KeyCode.J),Dash=Input.GetKey(KeyCode.K),Pause=Input.GetKey(KeyCode.P),Reset=Input.GetKey(KeyCode.R),Enter=Input.GetKey(KeyCode.Return)};
    time+=Mathf.Min(.1f,Time.unscaledDeltaTime)*60;
    while(time>=1){g.Next(b);time--;}
 }
 void OnApplicationFocus(bool f){if(!f&&g.Started&&!g.Over)g.Pause=true;}
 Color32 C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
 public void Box(int x,int y,int w,int h,int col){
   if(w>0&&h>0){GUI.color=C(col);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
 }
 public void Text(int x,int y,int size,int col,string value){
    style.fontSize=size;style.normal.textColor=C(col);GUI.color=Color.white;
    GUI.Label(new Rect(x,y,960-x,size+12),value,style);
 }
 void OnGUI(){
    if(Event.current.type!=EventType.Repaint)return;
    if(style==null){style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false};}
    var prev=GUI.matrix;var tint=GUI.color;
    float k=Mathf.Min(Screen.width/960f,Screen.height/540f);
    GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-k*960)*.5f,(Screen.height-k*540)*.5f,0),Quaternion.identity,new Vector3(k,k,1));
    Art.Draw(g,this);GUI.matrix=prev;GUI.color=tint;
 }
}