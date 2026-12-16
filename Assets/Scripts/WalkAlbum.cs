using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public partial class Yamate
{
    string[] photos;
    int photoPage,photoIndex;
    int PhotoCount=>photos.Length+4;
    void OpenAlbum(){
        string dir=Path.Combine(dataRoot,"Photos");
        Directory.CreateDirectory(dir);
        photos=Directory.GetFiles(dir,"*.png").OrderByDescending(f=>f).ToArray();
        photoPage=0;Panels(Gallery);
    }
    Texture2D PhotoAt(int index)=>index<photos.Length?
        LoadImage(File.ReadAllBytes(photos[index])):Scenery(index-photos.Length);
    Texture2D SmallPrint(Texture2D source){
        var previous=RenderTexture.active;
        var temp=RenderTexture.GetTemporary(384,216);
        float ratio=(float)source.width/source.height/(16f/9);
        var scale=ratio>1?new Vector2(1/ratio,1):new Vector2(1,ratio);
        Graphics.Blit(source,temp,scale,(Vector2.one-scale)*.5f);
        RenderTexture.active=temp;
        var small=new Texture2D(384,216,TextureFormat.RGB24,false);
        small.ReadPixels(new Rect(0,0,384,216),0,0);small.Apply(false,true);
        RenderTexture.active=previous;RenderTexture.ReleaseTemporary(temp);
        localImages.Add(small);return small;
    }
    void PhotoAlbum(){
        FullPage("extra_cg_bg","extra_cg");
        int pages=(PhotoCount+14)/15,group=photoPage/11;
        Label(window,"散步相册    /    "+photos.Length+" 张照片    ·    4 张展望台明信片",72,70,900,34,16,Ink);
        for(int i=0;i<15;i++){
            int index=photoPage*15+i;
            var card=Area(window,"extra_cg_item"+i);
            Picture(card,"Card",Art("extra_cg_item0_normal"),0,0,222,141);
            if(index>=PhotoCount)continue;
            var tex=PhotoAt(index);
            Picture(card,"Postcard",SmallPrint(tex),10,13,192,108);
            if(index<photos.Length){localImages.Remove(tex);Destroy(tex);}
            ArtButton("extra_cg_item0_waku",()=>{photoIndex=index;Panels(PhotoView);},false,card);
        }
        for(int i=0;i<11&&group*11+i<pages;i++){
            int n=group*11+i;
            ArtButton("extra_cg_page"+(i+1).ToString("00"),()=>{photoPage=n;Panels(Gallery);},photoPage==n);
        }
        if(group>0)Link(window,"前一组",980,593,90,()=>{photoPage=(group-1)*11;Panels(Gallery);});
        if(pages>(group+1)*11)Link(window,"后一组",1080,593,90,()=>{photoPage=(group+1)*11;Panels(Gallery);});
    }
    void ChangePhoto(int d){
        photoIndex=(photoIndex+d+PhotoCount)%PhotoCount;
        photoPage=photoIndex/15;Panels(PhotoView);
    }
    void ViewPhoto(){
        Fill(overlay,Color.black);
        var tex=PhotoAt(photoIndex);
        var image=Picture(overlay,"Print",tex,0,0,tex.width,tex.height);
        image.transform.SetAsFirstSibling();image.rectTransform.pivot=Vector2.one*.5f;
        var fit=image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)tex.width/tex.height;
        var left=Box(overlay,"Previous",0,0,0,0);
        left.anchorMin=Vector2.zero;left.anchorMax=new Vector2(.5f,1);Hit(left,()=>ChangePhoto(-1)).hover=null;
        var right=Box(overlay,"Next",0,0,0,0);
        right.anchorMin=new Vector2(.5f,0);right.anchorMax=Vector2.one;Hit(right,()=>ChangePhoto(1)).hover=null;
        window.SetAsLastSibling();ArtButton("config_back",Back);
    }
    void BrowsePhoto(){
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.mouseScrollDelta.y>0)ChangePhoto(-1);
        else if(Input.GetKeyDown(KeyCode.RightArrow)||Input.mouseScrollDelta.y<0)ChangePhoto(1);
    }
}
