using UnityEditor;
using UnityEngine;
using System.IO;

class LocalTextures : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        var t = (TextureImporter)assetImporter;
        if (assetPath=="Assets/Brand/Anzu.png"){
            t.alphaIsTransparency=true;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            t.maxTextureSize=512;
            t.mipmapEnabled=false;
            t.wrapMode=TextureWrapMode.Clamp;
            return;
        }
        if (!assetPath.StartsWith("Assets/Resources/Local/")) return;
        string name = Path.GetFileNameWithoutExtension(assetPath);
        t.maxTextureSize = name == "StoneRings" ? 4096 : 2048;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        if (assetPath.StartsWith("Assets/Resources/Local/Clover/"))
        {
            t.npotScale = TextureImporterNPOTScale.None;
            t.alphaIsTransparency = true;
            t.mipmapEnabled = false;
            t.wrapMode = TextureWrapMode.Clamp;
            return;
        }
        if (name == "nor_gl" || name.EndsWith("-normal")) t.textureType = TextureImporterType.NormalMap;
        if (name.StartsWith("Harbor") || name.StartsWith("Cape"))
        {
            t.textureShape = TextureImporterShape.TextureCube;
            t.generateCubemap = TextureImporterGenerateCubemap.Cylindrical;
            t.maxTextureSize = 1024;
        }
        if (name.StartsWith("art") || name.Contains("leaves") || name == "shrub_04" || name == "atri_face_BC")
        {
            t.alphaIsTransparency = true;
            t.mipMapsPreserveCoverage = true;
        }
        if (name=="MilkyWay"){
            t.maxTextureSize=8192;
            t.sRGBTexture=false;
            t.alphaSource=TextureImporterAlphaSource.None;
            t.textureCompression=TextureImporterCompression.CompressedHQ;
            t.filterMode=FilterMode.Trilinear;
            t.wrapModeV=TextureWrapMode.Clamp;
        }
        if(name.EndsWith("-mask")||name.EndsWith("-height")){
            t.sRGBTexture=false;t.alphaIsTransparency=false;
            t.alphaSource=TextureImporterAlphaSource.FromInput;
        }
        if(assetPath.EndsWith(".jpg")||name.EndsWith("-mask")||name.Contains("jacaranda")||name=="shrub_04"){
            t.textureCompression=TextureImporterCompression.CompressedHQ;
            t.streamingMipmaps=true;t.mipmapEnabled=true;
        }
        if (name is "BayDay" or "BayNight")
        {
            t.maxTextureSize = 8192;
            t.textureCompression = TextureImporterCompression.CompressedHQ;
            t.wrapMode = TextureWrapMode.Clamp;
        }
        t.anisoLevel = 6;
    }
}
