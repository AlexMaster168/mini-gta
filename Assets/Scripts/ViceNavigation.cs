using UnityEngine;

namespace SunsetState
{
    public sealed partial class GameRoot
    {
        Texture2D viceMap;
        const float ViceMapSpan=2200,MainlandMapDepth=WorldLimits.Depth;
        Vector3 RegionMapMin=>OnVice?ViceCityIsland.Center-new Vector3(1100,0,1100):new Vector3(WorldLimits.MinX,0,WorldLimits.MinZ);
        float RegionMapWidth=>OnVice?ViceMapSpan:WorldLimits.Width;
        float RegionMapDepth=>OnVice?ViceMapSpan:MainlandMapDepth;
        void CreateViceMap()
        {
            viceMap=new Texture2D(512,512){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[512*512];
            for(int y=0;y<512;y++)for(int x=0;x<512;x++)
            {
                float wx=x/511f*ViceMapSpan-1100,wz=y/511f*ViceMapSpan-1100;
                Color color=new Color(.09f,.39f,.5f);
                if(Mathf.Abs(wx)<800&&Mathf.Abs(wz)<900)color=new Color(.79f,.73f,.52f);
                bool road=Mathf.Abs(wx)<710&&Mathf.Abs(wz)<710&&(Mathf.Abs(wx-Mathf.Round(wx/160)*160)<12||Mathf.Abs(wz-Mathf.Round(wz/160)*160)<12);
                if(road)color=new Color(.32f,.38f,.42f);
                if(Mathf.Abs(wx)<125&&Mathf.Abs(wz-685)<16)color=new Color(.6f,.63f,.64f);
                if(wx>700&&wx<785&&Mathf.Abs(wz)<850)color=new Color(.92f,.85f,.64f);
                pixels[y*512+x]=color;
            }
            viceMap.SetPixels(pixels);viceMap.Apply();
        }
        void DrawRegionMapTexture(Rect rect,bool full)
        {
            if(OnVice&&!viceMap)CreateViceMap();
            var texture=OnVice?viceMap:map;
            Vector3 min=OnVice?ViceCityIsland.Center-new Vector3(1100,0,1100):new Vector3(WorldLimits.MinX,0,WorldLimits.MinZ);
            float width=OnVice?ViceMapSpan:WorldLimits.Width,depth=OnVice?ViceMapSpan:WorldLimits.Depth;
            if(full&&!mapFocused){GUI.DrawTextureWithTexCoords(rect,texture,new Rect(0,0,1,RegionMapDepth/depth));return;}
            Vector3 center=full?mapCenter:SavePosition;float span=full?mapSpan:1300;
            GUI.DrawTextureWithTexCoords(rect,texture,new Rect((center.x-span*.5f-min.x)/width,(center.z-span*.5f-min.z)/depth,span/width,span/depth));
        }
    }
}
