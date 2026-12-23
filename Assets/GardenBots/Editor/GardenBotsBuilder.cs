using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using GardenBots.Assets;

namespace GardenBots.EditorTools
{
    public static class GardenBotsBuilder
    {
        const string Root="Assets/GardenBots";
        const string Gen=Root+"/Generated";
        static readonly Dictionary<string,Material> Mats=new Dictionary<string,Material>();
        static readonly string[] Robots={"Seeder","Irrigator","Harvester","Maintenance"};
        static readonly Dictionary<string,string> WorkEffects=new Dictionary<string,string>{{"Seeder","SeedScatter"},{"Irrigator","WaterSpray"},{"Harvester","HarvestLeaves"},{"Maintenance","Dust"}};
        static readonly Dictionary<string,string> WorkSounds=new Dictionary<string,string>{{"Seeder","SeedDrop"},{"Irrigator","WaterSpray"},{"Harvester","Harvest"},{"Maintenance","Mechanical"}};
        static void Folder(string path) { if(AssetDatabase.IsValidFolder(path))return; string parent=Path.GetDirectoryName(path).Replace('\\','/');Folder(parent);AssetDatabase.CreateFolder(parent,Path.GetFileName(path)); }
        static void Save<T>(T asset,string path) where T:UnityEngine.Object { if(AssetDatabase.LoadAssetAtPath<T>(path)) AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(asset,path); }
        [MenuItem("Garden Bots/Build Full Asset Pack")]
        public static void Build()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(AssetDatabase.IsValidFolder(Gen) && !EditorUtility.DisplayDialog("Garden Bots","Generated içindeki mevcut prefab, materyal ve sahneler yeniden oluşturulacak. Kendi değişikliklerinizi önce başka bir klasöre kopyalayın.","Yeniden oluştur","İptal"))return;
            try {
                Folder(Gen); foreach(var f in new[]{"Materials","Prefabs","Effects","Controllers","Scenes"})Folder(Gen+"/"+f);
                EditorUtility.DisplayProgressBar("Garden Bots","Materials",.1f);CreateMaterials();ConfigureUI();
                EditorUtility.DisplayProgressBar("Garden Bots","Particles",.25f);CreateEffects();
                var files=AssetDatabase.FindAssets("t:Model",new[]{Root+"/Models"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p).ToArray();
                for(int i=0;i<files.Length;i++){EditorUtility.DisplayProgressBar("Garden Bots",Path.GetFileName(files[i]),.3f+.5f*i/Mathf.Max(1,files.Length));BuildPrefab(files[i]);}
                EditorUtility.DisplayProgressBar("Garden Bots","Scenes",.86f);BuildScene(true);BuildScene(false);AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("Garden Bots","Oluşturuldu! Generated/Scenes/Greenhouse_Demo ve Outdoor_Garden sahnelerini açabilirsiniz.","Tamam");
            } catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Garden Bots","Paket oluştururken hata: "+e.Message+". Console'a bakın.","Tamam");} finally{EditorUtility.ClearProgressBar();}
        }
        static Color RGB(float r,float g,float b)=>new Color(r,g,b,1);
        static void Make(string n,Color color,float metal,float rough,string texture=null)
        {
            string path=Gen+"/Materials/"+n+".mat";var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");if(shader==null)throw new Exception("No compatible Lit shader found");
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}else m.shader=shader;
            if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);if(m.HasProperty("_Color"))m.SetColor("_Color",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",1-rough);if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",1-rough);
            if(texture!=null){var t=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Textures/"+texture+".png");if(t){m.mainTexture=t;if(m.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",t);}}
            if(n=="Glass"){
                color.a=.16f;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);if(m.HasProperty("_Color"))m.SetColor("_Color",color);
                m.SetOverrideTag("RenderType","Transparent");if(m.HasProperty("_Surface"))m.SetFloat("_Surface",1);if(m.HasProperty("_Mode"))m.SetFloat("_Mode",3);m.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);m.SetInt("_ZWrite",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.EnableKeyword("_ALPHABLEND_ON");m.DisableKeyword("_ALPHATEST_ON");m.renderQueue=(int)RenderQueue.Transparent;if(m.HasProperty("_Cull"))m.SetFloat("_Cull",0);
            }
            if(n.StartsWith("Led")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*1.8f);}
            if(n.StartsWith("Leaf") && m.HasProperty("_Cull"))m.SetFloat("_Cull",0);
            Mats[n]=m;EditorUtility.SetDirty(m);
        }
        static void ConfigureUI(){
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Root+"/UI"})){var path=AssetDatabase.GUIDToAssetPath(guid);var im=AssetImporter.GetAtPath(path) as TextureImporter;if(im==null)continue;im.textureType=TextureImporterType.Sprite;im.spriteImportMode=SpriteImportMode.Single;im.alphaIsTransparency=true;im.mipmapEnabled=false;im.SaveAndReimport();}
        }
        static void CreateMaterials(){Mats.Clear();
            Make("Aluminium",RGB(.40f,.47f,.50f),.82f,.28f);Make("Steel",RGB(.12f,.15f,.16f),.82f,.35f);Make("Rubber",RGB(.035f,.043f,.045f),.05f,.86f);Make("WhitePowder",RGB(.76f,.79f,.73f),.2f,.39f);Make("SafetyOrange",RGB(.83f,.25f,.045f),.24f,.40f);Make("WaterBlue",RGB(.07f,.28f,.45f),.27f,.35f);Make("HarvestGreen",RGB(.19f,.37f,.21f),.24f,.42f);Make("Glass",RGB(.66f,.83f,.84f),.05f,.07f);Make("Screen",RGB(.015f,.048f,.048f),.28f,.23f);Make("LedGreen",RGB(.25f,.85f,.32f),.05f,.3f);Make("LedAmber",RGB(1,.51f,.08f),.1f,.3f);
            Make("Soil",Color.white,0,.95f,"Soil");Make("Concrete",Color.white,0,.77f,"Concrete");Make("Wood",Color.white,0,.8f,"Wood");Make("Gravel",Color.white,0,.9f,"Gravel");Make("Leaf",RGB(.09f,.29f,.075f),0,.57f);Make("LeafLight",RGB(.24f,.48f,.13f),0,.57f);Make("Stem",RGB(.20f,.34f,.085f),0,.66f);Make("Tomato",RGB(.75f,.085f,.045f),0,.4f);Make("Pot",RGB(.5f,.23f,.12f),0,.68f);Make("Water",RGB(.18f,.54f,.75f),0,.12f);Make("Cream",RGB(.80f,.79f,.65f),.05f,.55f);Make("Seed",RGB(.55f,.35f,.14f),0,.8f);Make("BlackPlastic",RGB(.075f,.09f,.09f),.12f,.51f);Make("Yellow",RGB(.87f,.64f,.1f),.16f,.45f);
        }
        static string PrefabPath(string name)=>Gen+"/Prefabs/"+name+".prefab";
        static GameObject Prefab(string name)=>AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(name));
        static GameObject Effect(string name)=>AssetDatabase.LoadAssetAtPath<GameObject>(Gen+"/Effects/"+name+".prefab");
        static AudioClip Sound(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+name+".wav");
        static void ConfigureImport(string path,bool robot)
        {
            var im=(ModelImporter)AssetImporter.GetAtPath(path);im.importAnimation=robot;im.importCameras=false;im.importLights=false;im.animationType=ModelImporterAnimationType.Generic;im.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;im.SaveAndReimport();
            if(!robot)return;
            im=(ModelImporter)AssetImporter.GetAtPath(path);var defaults=im.defaultClipAnimations;if(defaults.Length==0)throw new Exception("Robot animation FBX missing: "+path);
            float start=defaults[0].firstFrame;string take=defaults[0].takeName;string[] names={"Idle","Move","Work","Success"};var clips=new ModelImporterClipAnimation[4];
            for(int i=0;i<4;i++)clips[i]=new ModelImporterClipAnimation{name=names[i],takeName=take,firstFrame=start+i*30,lastFrame=Mathf.Min(start+i*30+29,defaults[0].lastFrame),loopTime=i<2,loopPose=i<2};im.clipAnimations=clips;im.SaveAndReimport();
        }
        static Material Resolve(Material source){if(!source)return Mats["WhitePowder"];string n=source.name.Replace(" (Instance)","");if(Mats.TryGetValue(n,out var m))return m;foreach(var pair in Mats)if(n.StartsWith(pair.Key+".",StringComparison.Ordinal))return pair.Value;return source;}
        static void BuildPrefab(string path)
        {
            string name=Path.GetFileNameWithoutExtension(path);bool robot=path.Contains("/Robots/");ConfigureImport(path,robot);
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!model)throw new Exception("Cannot load "+path);var wrapper=new GameObject(name);
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(model);visual.name="Visual";visual.transform.SetParent(wrapper.transform,false);
            foreach(var r in visual.GetComponentsInChildren<MeshRenderer>(true))r.sharedMaterials=r.sharedMaterials.Select(Resolve).ToArray();
            if(robot){
                string kind=name.Replace("_Robot","");Animator a=visual.GetComponent<Animator>();if(!a)a=visual.AddComponent<Animator>();a.runtimeAnimatorController=Controller(kind,path);a.applyRootMotion=false;
                var work=(GameObject)PrefabUtility.InstantiatePrefab(Effect(WorkEffects[kind]));work.transform.SetParent(wrapper.transform,false);work.transform.localPosition=new Vector3(0,.45f,-.6f);work.transform.localRotation=Quaternion.Euler(85,0,0);
                var success=(GameObject)PrefabUtility.InstantiatePrefab(Effect("TaskComplete"));success.transform.SetParent(wrapper.transform,false);success.transform.localPosition=new Vector3(0,.75f,0);
                var audio=wrapper.AddComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=.8f;audio.volume=.6f;
                wrapper.AddComponent<GardenBotVisuals>().Configure(a,work.GetComponent<ParticleSystem>(),success.GetComponent<ParticleSystem>(),audio,Sound(WorkSounds[kind]),Sound("Success"));
                var col=wrapper.AddComponent<BoxCollider>();col.center=new Vector3(0,.4f,0);col.size=new Vector3(1.15f,.8f,1.15f);
            }else if(!name.StartsWith("Greenhouse_")&&!path.Contains("/Plants/")){
                var renderers=wrapper.GetComponentsInChildren<Renderer>();if(renderers.Length>0){Bounds b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);var c=wrapper.AddComponent<BoxCollider>();c.center=wrapper.transform.InverseTransformPoint(b.center);c.size=b.size;}
            }
            PrefabUtility.SaveAsPrefabAsset(wrapper,PrefabPath(name));UnityEngine.Object.DestroyImmediate(wrapper);
        }
        static AnimatorController Controller(string kind,string modelPath)
        {
            string p=Gen+"/Controllers/"+kind+".controller";
            if(AssetDatabase.LoadAssetAtPath<AnimatorController>(p))AssetDatabase.DeleteAsset(p);
            var c=AnimatorController.CreateAnimatorControllerAtPath(p);c.AddParameter("Moving",AnimatorControllerParameterType.Bool);c.AddParameter("Work",AnimatorControllerParameterType.Trigger);c.AddParameter("Success",AnimatorControllerParameterType.Trigger);
            var sm=c.layers[0].stateMachine;var clips=AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<AnimationClip>().GroupBy(x=>x.name).ToDictionary(x=>x.Key,x=>x.First());var states=new Dictionary<string,AnimatorState>();
            string[] names={"Idle","Move","Work","Success"};for(int i=0;i<4;i++){var s=sm.AddState(names[i],new Vector3(250,50+i*70));if(clips.TryGetValue(names[i],out var clip))s.motion=clip;else Debug.LogWarning("Missing imported clip "+kind+" / "+names[i]);states[names[i]]=s;}sm.defaultState=states["Idle"];
            var im=states["Idle"].AddTransition(states["Move"]);im.hasExitTime=false;im.duration=.1f;im.AddCondition(AnimatorConditionMode.If,0,"Moving");var mi=states["Move"].AddTransition(states["Idle"]);mi.hasExitTime=false;mi.duration=.1f;mi.AddCondition(AnimatorConditionMode.IfNot,0,"Moving");
            foreach(var n in new[]{"Work","Success"}){var t=sm.AddAnyStateTransition(states[n]);t.hasExitTime=false;t.duration=.04f;t.canTransitionToSelf=false;t.AddCondition(AnimatorConditionMode.If,0,n);var back=states[n].AddTransition(states["Idle"]);back.hasExitTime=true;back.exitTime=.98f;back.duration=.05f;}
            return c;
        }
        static void CreateEffects(){
            CreateEffect("WaterSpray",RGB(.36f,.70f,.92f),24,.045f,1.8f,.8f,1.0f,.45f,ParticleSystemShapeType.Cone);
            CreateEffect("SeedScatter",RGB(.67f,.43f,.17f),14,.055f,.8f,.75f,1.0f,.5f,ParticleSystemShapeType.Cone);
            CreateEffect("HarvestLeaves",RGB(.31f,.64f,.18f),18,.07f,1.1f,.7f,.6f,.35f,ParticleSystemShapeType.Sphere);
            CreateEffect("Dust",new Color(.64f,.49f,.33f,.65f),26,.14f,.5f,.95f,.1f,.65f,ParticleSystemShapeType.Sphere);
            CreateEffect("TaskComplete",RGB(.98f,.79f,.18f),22,.075f,1.3f,.7f,-.2f,.6f,ParticleSystemShapeType.Sphere);
            CreateEffect("Recharge",RGB(.31f,.92f,.44f),20,.06f,.8f,.8f,-.3f,.55f,ParticleSystemShapeType.Sphere);
        }
        static void CreateEffect(string name,Color color,short count,float size,float speed,float life,float gravity,float radius,ParticleSystemShapeType shapeType)
        {
            var go=new GameObject(name);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=false;main.playOnAwake=false;main.duration=.6f;main.startLifetime=life;main.startSpeed=new ParticleSystem.MinMaxCurve(speed*.55f,speed);main.startSize=new ParticleSystem.MinMaxCurve(size*.6f,size);main.startColor=color;main.gravityModifier=gravity;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0f,count)});var shape=ps.shape;shape.shapeType=shapeType;shape.radius=radius;shape.angle=30;
            var col=ps.colorOverLifetime;col.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.9f,.55f),new GradientAlphaKey(0,1)});col.color=g;
            var sz=ps.sizeOverLifetime;sz.enabled=true;sz.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,.12f));
            string mpath=Gen+"/Materials/Particle_"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(mpath);if(!m){var sh=Shader.Find("Universal Render Pipeline/Particles/Unlit")??Shader.Find("Particles/Standard Unlit");if(sh==null)sh=Shader.Find("Unlit/Transparent");m=new Material(sh);AssetDatabase.CreateAsset(m,mpath);}var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Textures/Particle.png");if(tex){m.mainTexture=tex;if(m.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",tex);}if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",Color.white);if(m.HasProperty("_Surface"))m.SetFloat("_Surface",1);m.SetOverrideTag("RenderType","Transparent");m.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);m.SetInt("_ZWrite",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.renderQueue=(int)RenderQueue.Transparent;
            var rend=go.GetComponent<ParticleSystemRenderer>();rend.sharedMaterial=m;rend.renderMode=ParticleSystemRenderMode.Billboard;rend.shadowCastingMode=ShadowCastingMode.Off;PrefabUtility.SaveAsPrefabAsset(go,Gen+"/Effects/"+name+".prefab");UnityEngine.Object.DestroyImmediate(go);
        }
        static GameObject Place(string name,Vector3 pos,Transform parent,float yaw=0){var p=Prefab(name);if(!p)throw new Exception("Prefab missing: "+name);var g=(GameObject)PrefabUtility.InstantiatePrefab(p);g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localRotation=Quaternion.Euler(0,yaw,0);return g;}
        static Transform Group(string n)=>new GameObject(n).transform;
        static void Bed(float x,float z,Transform beds,Transform plants,int index){Place("Raised_Bed",new Vector3(x,0,z),beds);string[] stages={"Sprout","Growing","Ready"};for(int row=0;row<3;row++)for(int j=0;j<3;j++){string crop=(index%2==0?"Tomato":"Lettuce")+"_"+stages[(index+row)%3];Place(crop,new Vector3(x+(row-1)*.58f,.46f,z+(j-1)*.82f),plants,j*25+index*11);}if(index%3==0)Place("Weed",new Vector3(x+.7f,.46f,z+.86f),plants);}
        static void BuildScene(bool inside)
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var ground=Group("Ground");var structure=Group("Structure");var beds=Group("Growing_Beds");var plants=Group("Crops");var props=Group("Equipment");var robots=Group("Robots");
            for(int x=-2;x<=2;x++)for(int z=-2;z<=2;z++)Place(inside&&Math.Abs(x)<=1?"Concrete_Tile":"Gravel_Tile",new Vector3(x*3,0,z*3),ground);
            if(inside){for(int z=-1;z<=1;z++)Place("Greenhouse_Bay",new Vector3(0,0,z*3),structure);Place("Greenhouse_Endwall",new Vector3(0,0,-4.5f),structure);Place("Greenhouse_Endwall",new Vector3(0,0,4.5f),structure,180);}
            int index=0;foreach(float x in new[]{-1.72f,1.72f})foreach(float z in new[]{-2.6f,.4f})Bed(x,z,beds,plants,index++);
            Place("Work_Bench",new Vector3(-1.7f,0,3.6f),props);Place("Seed_Bag",new Vector3(-1.9f,.99f,3.6f),props);Place("Full_Tomato_Crate",new Vector3(-1.2f,.99f,3.6f),props);Place("Water_Reservoir",new Vector3(2.3f,0,3.7f),props);Place("Control_Panel",new Vector3(1.3f,0,3.8f),props);Place("Produce_Crate",new Vector3(-2.1f,0,2.3f),props);Place("Plant_Pot",new Vector3(2.25f,0,2.3f),props);
            for(int i=0;i<Robots.Length;i++){float x=(i%2==0?-1:1)*.65f;float z= i<2?-4.1f:2.35f;Place("Charging_Dock",new Vector3(x,0,z+(i<2?-.1f:.7f)),props,i<2?180:0);var robot=Place(Robots[i]+"_Robot",new Vector3(x,.08f,z),robots,i<2?180:0);var vis=robot.GetComponent<GardenBotVisuals>();var so=new SerializedObject(vis);so.FindProperty("showcaseLoop").boolValue=true;so.ApplyModifiedPropertiesWithoutUndo();}
            var camObj=new GameObject("Main Camera");camObj.tag="MainCamera";var cam=camObj.AddComponent<Camera>();camObj.AddComponent<AudioListener>();cam.orthographic=true;cam.orthographicSize=7.4f;camObj.transform.position=new Vector3(9.8f,9.2f,-12f);camObj.transform.LookAt(new Vector3(0,.65f,0));cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=RGB(.77f,.83f,.81f);
            var sunObj=new GameObject("Sun");var sun=sunObj.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.2f;sun.shadows=LightShadows.Soft;sunObj.transform.rotation=Quaternion.Euler(47,-40,0);RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=RGB(.62f,.65f,.62f);
            EditorSceneManager.SaveScene(scene,Gen+"/Scenes/"+(inside?"Greenhouse_Demo":"Outdoor_Garden")+".unity");
        }
    }
}
