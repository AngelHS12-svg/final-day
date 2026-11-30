using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace FinalDay
{
    public sealed class SurvivalDemoBootstrap : MonoBehaviour
    {
        public Material[] palette;
        NavMeshDataInstance navigation;
        NavMeshData navigationData;
        Transform world;
        SurvivalSession session;

        void Start()
        {
            Random.InitState(418);
            LowPolyFactory.SetPalette(palette);
            world = new GameObject("Escenario · Bosque de Santa Lucía").transform;
            Lighting();
            Landscape();
            House(new Vector3(-7,0,3), false);
            House(new Vector3(8,0,9), true);
            Camp();
            Refuge();
            Physics.SyncTransforms();
            BakeNavigation();
            CreatePlayer();
            SpawnZombies();
            session.gameObject.AddComponent<GameAudio>();
            session.gameObject.AddComponent<RuntimePerformanceRecorder>();
            new GameObject("Interfaz").AddComponent<SurvivalHud>().session = session;
            new GameObject("Eventos de interfaz", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        GameObject Box(string name, Vector3 position, Vector3 size, string color, bool solid = true)
            => LowPolyFactory.Box(name, world, position, size, color, solid);

        void Lighting()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.34f,.43f,.49f);
            RenderSettings.ambientEquatorColor = new Color(.21f,.26f,.22f);
            RenderSettings.ambientGroundColor = new Color(.12f,.13f,.10f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(.45f,.55f,.52f); RenderSettings.fogDensity = .012f;
            var sun = new GameObject("Sol de última hora").AddComponent<Light>();
            sun.type=LightType.Directional; sun.color=new Color(1,.86f,.65f); sun.intensity=1.3f;
            sun.shadows=LightShadows.Soft; sun.transform.rotation=Quaternion.Euler(42,-35,0); sun.shadowStrength=.8f;
            RenderSettings.sun=sun;
        }

        void Landscape()
        {
            Box("Suelo",new Vector3(0,-.3f,2),new Vector3(55,.6f,55),"grass");
            Box("Camino",new Vector3(0,.008f,0),new Vector3(3,.015f,38),"dirt",false);
            Box("Camino transversal",new Vector3(0,.012f,1),new Vector3(23,.02f,2.2f),"dirt",false);
            Box("Acceso al garaje",new Vector3(7,.015f,3),new Vector3(2,.025f,12),"dirt",false);
            Box("Límite norte",new Vector3(0,1,28),new Vector3(55,2,.5f),"wood");
            Box("Límite sur",new Vector3(0,1,-25),new Vector3(55,2,.5f),"wood");
            Box("Límite este",new Vector3(27,1,2),new Vector3(.5f,2,54),"wood");
            Box("Límite oeste",new Vector3(-27,1,2),new Vector3(.5f,2,54),"wood");
            for(var i=0;i<60;i++)
            {
                var p=new Vector3(Random.Range(-25f,25),0,Random.Range(-23f,26));
                // Keep the play route clear and use the trees to frame the playable pocket.
                if(Mathf.Abs(p.x)<15 && p.z>-20 && p.z<17) continue;
                LowPolyFactory.Tree(world,p,Random.Range(.7f,1.3f));
            }
            for(var i=0;i<90;i++)
            {
                var p=new Vector3(Random.Range(-25f,25),.015f,Random.Range(-23f,26));
                if(Mathf.Abs(p.x)<2 || (p.x>-13&&p.x<-1&&p.z>-3&&p.z<9) || (p.x>3&&p.x<13&&p.z>4&&p.z<14)) continue;
                var scale=Random.Range(.3f,1.1f);
                LowPolyFactory.Faceted("Matorral",world,p+Vector3.up*scale*.2f,new Vector3(scale,.45f*scale,scale),i%3==0?"grassLight":"leaf");
            }
            foreach(var p in new[]{new Vector3(-16,0,-9),new Vector3(15,0,17),new Vector3(-18,0,12),new Vector3(18,0,-15)})
            {
                var rock=LowPolyFactory.Faceted("Roca",world,p+Vector3.up*.5f,new Vector3(2,1.5f,1.7f),"metal");
                rock.AddComponent<BoxCollider>().size=new Vector3(.7f,.7f,.7f);
            }
        }

        void House(Vector3 center, bool garage)
        {
            var c=center;
            var color=garage?"trim":"plaster";
            Box("Cimiento",c+new Vector3(0,.06f,0),new Vector3(10,.12f,10),"metal");
            Box("Piso interior",c+new Vector3(0,.14f,0),new Vector3(9.6f,.12f,9.6f),garage?"road":"wood");
            Box("Pared posterior",c+new Vector3(0,1.6f,5),new Vector3(10,3.2f,.25f),color);
            Box("Pared oeste",c+new Vector3(-5,1.6f,0),new Vector3(.25f,3.2f,10),color);
            // An accessible, full-height broken-window route on the east side.
            Box("Pared este norte",c+new Vector3(5,1.6f,2.9f),new Vector3(.25f,3.2f,4.2f),color);
            Box("Pared este sur",c+new Vector3(5,1.6f,-3),new Vector3(.25f,3.2f,4),color);
            Box("Marco superior ventana",c+new Vector3(5,2.85f,-.1f),new Vector3(.35f,.7f,1.9f),"trim");
            var pane=Box("Ventana rompible",c+new Vector3(5,1.35f,-.1f),new Vector3(.08f,2.3f,1.75f),"glass");
            pane.layer=8;
            pane.AddComponent<BreakableWindow>(); AddObstacle(pane);
            Box("Fachada izquierda",c+new Vector3(-3,1.6f,-5),new Vector3(4,3.2f,.25f),color);
            Box("Fachada derecha",c+new Vector3(3,1.6f,-5),new Vector3(4,3.2f,.25f),color);
            Box("Dintel",c+new Vector3(0,2.95f,-5),new Vector3(2,.5f,.3f),"trim");
            var hinge=new GameObject("Bisagra").transform; hinge.SetParent(world,false); hinge.localPosition=c+new Vector3(-1,.2f,-5);
            var panel=LowPolyFactory.Box("Puerta",hinge,new Vector3(1,1.3f,0),new Vector3(2,2.6f,.14f),garage?"metal":"wood",true);
            panel.layer=8;
            var door=panel.AddComponent<HouseDoor>(); door.hinge=hinge; door.doorCollider=panel.GetComponent<BoxCollider>(); door.requiresKey=!garage;
            AddObstacle(panel);
            LowPolyFactory.Box("Manija",hinge,new Vector3(1.75f,1.2f,-.12f),new Vector3(.15f,.09f,.13f),"orange");
            // The roof is present in first/third person and hidden only for the tactical camera.
            var roof=Box("Techo",c+new Vector3(0,3.25f,0),new Vector3(10.6f,.3f,10.6f),"roof");
            roof.layer=9; roof.AddComponent<RoofVisibility>();
            Box("Porche",c+new Vector3(0,.06f,-5.8f),new Vector3(5,.12f,1.5f),"wood");
            LowPolyFactory.Label(garage?"TALLER 02\nPELIGRO · MUTACIÓN":"CASA 01\nSUMINISTROS MÉDICOS",world,c+new Vector3(0,2.3f,-5.18f),.08f);
            if(garage)
            {
                Table(c+new Vector3(-3,0,2),"metal");
                Container(c+new Vector3(-3,1.05f,2),"Caja de herramientas","scrap","Piezas recuperadas",4,"orange");
                Ammo(c+new Vector3(2,.5f,-2),24);
                Box("Neumáticos",c+new Vector3(3,.4f,3),new Vector3(1.5f,.8f,1.5f),"dark");
                Box("Palé de madera",c+new Vector3(-2,.15f,-2),new Vector3(2,.25f,1.2f),"wood");
                Container(c+new Vector3(-2,.45f,-2),"Recuperar tablas del palé","scrap","Piezas recuperadas",2,"wood");
            }
            else
            {
                Table(c+new Vector3(-2.5f,0,-5.8f),"wood");
                var key=Box("Llave de la casa",c+new Vector3(-2.5f,1.05f,-5.8f),new Vector3(.28f,.07f,.12f),"orange");
                Pickup(key,"house-key","Llave de la casa",1,ItemRarity.Uncommon);
                Box("Tabique",c+new Vector3(1,1.6f,1),new Vector3(5.8f,3.2f,.2f),"plaster");
                Table(c+new Vector3(-3,0,-2),"wood");
                Medkit(c+new Vector3(-3,1.13f,-2));
                Container(c+new Vector3(3,1,-2),"Registrar armario médico","bandage","Vendas",2,"cream");
                Box("Base del armario",c+new Vector3(3,.4f,-2),new Vector3(1.1f,.8f,.6f),"trim");
                Table(c+new Vector3(2.7f,0,3.2f),"wood");
                var radio=LowPolyFactory.Radio(world,c+new Vector3(2.7f,1.18f,3.2f));
                Pickup(radio,"radio","Radio de emergencia",1,ItemRarity.Rare);
                Container(c+new Vector3(-3,.4f,3.3f),"Registrar caja de repuestos","scrap","Piezas recuperadas",4,"metal");
                Box("Cama",c+new Vector3(.2f,.32f,3.2f),new Vector3(1.4f,.5f,2.3f),"cream");
                Box("Manta",c+new Vector3(.2f,.6f,3.5f),new Vector3(1.45f,.08f,1.5f),"jacket",false);
            }
        }

        static void AddObstacle(GameObject go)
        {
            var obstacle=go.AddComponent<NavMeshObstacle>(); obstacle.shape=NavMeshObstacleShape.Box;
            obstacle.size=Vector3.one; obstacle.carving=true; obstacle.carveOnlyStationary=false;
        }

        void Table(Vector3 p,string color)
        {
            Box("Mesa",p+new Vector3(0,.88f,0),new Vector3(1.5f,.15f,.75f),color);
            foreach(var x in new[]{-.6f,.6f}) foreach(var z in new[]{-.25f,.25f})
                Box("Pata de mesa",p+new Vector3(x,.4f,z),new Vector3(.1f,.8f,.1f),color);
        }

        void Camp()
        {
            var p=new Vector3(11,0,-8);
            Box("Suelo del campamento",p+Vector3.up*.02f,new Vector3(8,.03f,8),"dirt",false);
            var tent=Box("Tienda de campaña",p+new Vector3(1,1,1),new Vector3(2,2,2.8f),"jacket");
            tent.transform.rotation=Quaternion.Euler(0,0,15);
            LowPolyFactory.Faceted("Lona superior",world,p+new Vector3(1,1.8f,1),new Vector3(3,1.4f,3.1f),"trim");
            Container(p+new Vector3(-1,.4f,-1),"Registrar caja del campamento","scrap","Piezas recuperadas",2,"wood");
            Medkit(p+new Vector3(-2,.35f,2));
            Ammo(p+new Vector3(2,.2f,-2),12);
            LowPolyFactory.Label("CAMPAMENTO ABANDONADO",world,p+new Vector3(0,2,-3.5f),.09f);
        }

        void Refuge()
        {
            var p=new Vector3(0,0,-18);
            Box("Plataforma del refugio",p+new Vector3(0,.05f,0),new Vector3(7,.1f,5),"wood");
            var marker=LowPolyFactory.Primitive(PrimitiveType.Cylinder,"Zona de extracción",world,p+Vector3.up*.12f,new Vector3(4,.03f,4),"safe");
            session=new GameObject("Partida").AddComponent<SurvivalSession>(); session.refuge=marker.transform;
            session.progress=session.gameObject.AddComponent<RefugeProgress>();
            var extraction = new GameObject("Trigger de extracción");
            extraction.transform.SetParent(world, false);
            extraction.transform.position = p;
            extraction.layer = 10;
            session.extractionZone = extraction.AddComponent<ExtractionZone>();
            session.extractionZone.session = session;
            foreach(var x in new[]{-3f,3f})
            {
                Box("Poste",p+new Vector3(x,1.5f,0),new Vector3(.2f,3,.2f),"wood");
                Box("Lámpara de refugio",p+new Vector3(x,3,0),new Vector3(.35f,.45f,.35f),"orange",false);
            }
            Box("Caja de refugio",p+new Vector3(-2,.4f,1),new Vector3(1,.8f,1),"trim");
            var bench=BlenderArt.Create("FD_Workbench",world,p+new Vector3(2,0,1));
            if(bench==null) bench=Box("Banco del refugio",p+new Vector3(2,.5f,1),new Vector3(1.8f,1,.8f),"wood");
            else { var benchCollider=bench.AddComponent<BoxCollider>(); benchCollider.center=new Vector3(0,.5f,0); benchCollider.size=new Vector3(1.8f,1,.8f); }
            var benchStation=bench.AddComponent<RefugeStation>(); benchStation.progress=session.progress; benchStation.workbench=true;
            var locker=Box("Almacén del refugio",p+new Vector3(-2,.5f,-1.5f),new Vector3(1.2f,1,.6f),"metal");
            var lockerStation=locker.AddComponent<RefugeStation>(); lockerStation.progress=session.progress;
            Medkit(p+new Vector3(-2,.97f,1));
            LowPolyFactory.Label("REFUGIO\nREGRESA CON LOS SUMINISTROS",world,p+new Vector3(0,2,1.8f),.10f);
        }

        void Container(Vector3 p,string label,string id,string item,int quantity,string color)
        {
            var box=BlenderArt.Create("FD_SupplyCrate",world,p);
            if(box==null)
            {
                box=Box(label,p,new Vector3(.9f,.6f,.65f),color);
                LowPolyFactory.Box("Cierre",box.transform,new Vector3(0,0,-.52f),new Vector3(.13f,.25f,.04f),"dark");
            }
            else box.AddComponent<BoxCollider>().size=new Vector3(.95f,.65f,.72f);
            box.name=label;
            var supply=box.AddComponent<SupplyContainer>(); supply.label=label; supply.itemId=id; supply.itemLabel=item; supply.quantity=quantity;
        }

        void Medkit(Vector3 p) { var go=LowPolyFactory.Medkit(world,p); Pickup(go,"medkit","Botiquín",1,ItemRarity.Uncommon); }
        void Ammo(Vector3 p,int amount)
        {
            var go=BlenderArt.Create("FD_AmmoBox",world,p);
            if(go==null) go=Box("Munición de 9 mm",p,new Vector3(.4f,.25f,.25f),"orange");
            else go.AddComponent<BoxCollider>().size=new Vector3(.43f,.35f,.3f);
            Pickup(go,"ammo","Munición 9 mm",amount,ItemRarity.Common,60);
        }
        static void Pickup(GameObject go,string id,string label,int count,ItemRarity rarity,int limit=10)
        {
            var pickup=go.AddComponent<LootPickup>(); pickup.itemId=id; pickup.itemLabel=label; pickup.quantity=count; pickup.rarity=rarity; pickup.stackLimit=limit;
        }

        void BakeNavigation()
        {
            var bounds=new Bounds(new Vector3(0,3,2),new Vector3(56,14,56));
            var sources=new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(bounds,~((1<<2)|(1<<8)|(1<<9)|(1<<10)),NavMeshCollectGeometry.PhysicsColliders,0,new List<NavMeshBuildMarkup>(),sources);
            var settings=NavMesh.GetSettingsByIndex(0); settings.agentRadius=.30f; settings.agentHeight=1.8f; settings.agentClimb=.4f;
            navigationData=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
            if(navigationData==null) { Debug.LogError("Final Day: no se pudo generar la navegación."); return; }
            navigation=NavMesh.AddNavMeshData(navigationData);
        }

        void CreatePlayer()
        {
            var root=new GameObject("Superviviente"); root.layer=2; root.transform.position=new Vector3(0,.3f,-15);
            var controller=root.AddComponent<CharacterController>(); controller.height=1.8f; controller.radius=.28f; controller.center=Vector3.up*.9f; controller.stepOffset=.28f;
            root.AddComponent<PrototypeInput>(); session.player=root.AddComponent<SurvivorController>(); session.player.ControlsBlocked=true;
            session.backpack=root.AddComponent<Backpack>(); session.health=root.AddComponent<Vitality>();
            session.backpack.TryAdd("medkit","Botiquín",1,10,ItemRarity.Uncommon);
            var model=LowPolyFactory.Humanoid(root.transform,false); SetLayer(model,2);
            var cameraObject=new GameObject("Cámara principal"); cameraObject.tag="MainCamera";
            cameraObject.transform.position=session.player.EyePosition;
            var camera=cameraObject.AddComponent<Camera>(); camera.nearClipPlane=.05f; camera.farClipPlane=110; camera.fieldOfView=72;
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=RenderSettings.fogColor; cameraObject.AddComponent<AudioListener>();
            session.view=cameraObject.AddComponent<ViewRig>(); session.view.player=session.player; session.view.bodyRoot=model;
            session.view.SetMode(ViewMode.FirstPerson);
            session.player.View=session.view;
            var torch=new GameObject("Linterna").AddComponent<Light>(); torch.type=LightType.Spot; torch.range=16; torch.intensity=12;
            torch.spotAngle=62; torch.innerSpotAngle=30; torch.color=new Color(1,.91f,.72f); torch.shadows=LightShadows.Soft; torch.enabled=false;
            session.view.torch=torch;
            session.combat=root.AddComponent<PlayerCombat>(); session.combat.session=session;
            session.combat.pistolModel=LowPolyFactory.Pistol(cameraObject.transform,new Vector3(.24f,-.24f,.45f));
            var blade=new GameObject("Machete"); blade.transform.SetParent(cameraObject.transform,false); blade.transform.localPosition=new Vector3(.35f,-.35f,.5f);
            LowPolyFactory.Box("Mango",blade.transform,Vector3.zero,new Vector3(.07f,.24f,.07f),"wood");
            LowPolyFactory.Box("Hoja",blade.transform,new Vector3(0,.35f,.01f),new Vector3(.09f,.52f,.025f),"metal");
            LowPolyFactory.Box("Mano",blade.transform,new Vector3(0,-.07f,0),new Vector3(.12f,.13f,.12f),"skin");
            session.combat.meleeModel=blade;
            var flash=new GameObject("Destello de disparo").AddComponent<Light>(); flash.transform.SetParent(cameraObject.transform,false);
            flash.transform.localPosition=Vector3.forward*.5f; flash.type=LightType.Point; flash.color=new Color(1,.6f,.15f); flash.intensity=6; flash.range=4; flash.enabled=false;
            session.combat.muzzleFlash=flash;
        }

        void SpawnZombies()
        {
            var positions=new[]{new Vector3(-3,0,-5),new Vector3(-11,0,0),new Vector3(-5,0,6),new Vector3(11,0,-6),new Vector3(6,0,0),new Vector3(10,0,10),new Vector3(2,0,14)};
            var list=new List<ZombieBrain>();
            for(var i=0;i<positions.Length;i++)
            {
                if(!NavMesh.SamplePosition(positions[i],out var hit,4,NavMesh.AllAreas)) continue;
                var mutant=i==5;
                var root=new GameObject(mutant?"Mutante · El portador":"Zombi común"); root.layer=10; root.transform.position=hit.position;
                var collider=root.AddComponent<CapsuleCollider>(); collider.center=Vector3.up*(mutant?1.08f:.9f); collider.height=mutant?2.16f:1.8f; collider.radius=mutant?.4f:.28f;
                var health=root.AddComponent<Vitality>(); health.Initialize(mutant?180:68);
                var model=LowPolyFactory.Humanoid(root.transform,true,mutant);
                if(mutant) model.transform.localScale=Vector3.one*1.2f;
                var agent=root.AddComponent<NavMeshAgent>(); agent.speed=mutant?2.1f:1.5f; agent.angularSpeed=220; agent.acceleration=8;
                agent.radius=mutant?.38f:.28f; agent.height=1.8f; agent.stoppingDistance=mutant?1.25f:1.05f; agent.autoBraking=true;
                var brain=root.AddComponent<ZombieBrain>(); brain.session=session; brain.mutant=mutant; brain.displayName=mutant?"EL PORTADOR · MUTANTE RARO":"INFECTADO COMÚN";
                list.Add(brain);
            }
            session.zombies=list.ToArray();
        }

        static void SetLayer(GameObject go,int layer)
        {
            go.layer=layer; foreach(Transform child in go.transform) SetLayer(child.gameObject,layer);
        }

        void OnDestroy()
        {
            if(navigation.valid) navigation.Remove();
            if(navigationData!=null) Destroy(navigationData);
        }
    }
}
