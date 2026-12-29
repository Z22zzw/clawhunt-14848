using System;
using System.IO;
using UnityEngine;
// Available only to the explicit playback tests. Read the final native back buffer after OnGUI.
public static class AuditFrame {
  public static void Save(string id){
    string folder=Environment.GetEnvironmentVariable("REVIEW_FRAME_DIR");
    if(string.IsNullOrEmpty(folder)) return;
    int width=Screen.width,height=Screen.height;
    var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
    try {
      tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply(false);
      Directory.CreateDirectory(folder);
      File.WriteAllBytes(Path.Combine(folder,id+".png"),tex.EncodeToPNG());
      Debug.Log("PLAYER FRAME "+id+" "+width+"x"+height);
    } finally {UnityEngine.Object.Destroy(tex);}
  }
}
