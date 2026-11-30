using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace FinalDay
{
    public sealed class SurvivalHud : MonoBehaviour
    {
        public SurvivalSession session;
        readonly Color paper = new Color(.91f,.92f,.85f);
        readonly Color lime = new Color(.77f,.89f,.40f);
        readonly Color orange = new Color(.98f,.63f,.30f);
        Font font;
        Text objective, mode, healthText, ammo, prompt, notice, target, inventoryList, storage, menuTitle, menuBody, stats, timer;
        Image healthFill, searchFill, damage;
        GameObject inventory, menu, startButton, resumeButton, restartButton;
        Text crosshair;

        void Start()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas=gameObject.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=20;
            var scaler=gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900); scaler.matchWidthOrHeight=.5f;
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();

            var mission=Panel("Misión",transform,new Vector2(0,1),new Vector2(24,-24),new Vector2(510,148));
            Label(mission,"FINAL DAY   /   SALIDA 01",22,lime,20,-16,470,32);
            objective=Label(mission,"",18,paper,20,-58,475,78);
            timer=Label(transform,"",18,paper,-420,-28,396,32,new Vector2(1,1)); timer.alignment=TextAnchor.UpperRight;
            mode=Label(transform,"",16,lime,-430,-66,406,60,new Vector2(1,1)); mode.alignment=TextAnchor.UpperRight;
            crosshair=Label(transform,"+",25,paper,-15,15,30,35,new Vector2(.5f,.5f)); crosshair.alignment=TextAnchor.MiddleCenter;
            target=Label(transform,"",18,orange,-250,100,500,48,new Vector2(.5f,.5f)); target.alignment=TextAnchor.MiddleCenter;
            var life=Panel("Salud",transform,new Vector2(0,0),new Vector2(24,162),new Vector2(270,86));
            healthText=Label(life,"",19,paper,16,-10,240,30);
            var rail=Panel("Barra de salud",life,new Vector2(0,1),new Vector2(16,-51),new Vector2(238,12));
            rail.GetComponent<Image>().color=new Color(.20f,.25f,.22f);
            healthFill=Panel("Salud actual",rail,new Vector2(0,1),Vector2.zero,new Vector2(238,12)).GetComponent<Image>(); healthFill.color=lime;
            ammo=Label(transform,"",24,paper,-360,156,336,84,new Vector2(1,0)); ammo.alignment=TextAnchor.MiddleRight;
            var controls=Panel("Controles",transform,new Vector2(0,0),new Vector2(24,62),new Vector2(1552,42));
            Label(controls,"WASD mover   SHIFT correr   CLIC atacar   R recargar   Q arma   E interactuar   H botiquín   F linterna   V cámara   I mochila   ESC pausa",16,paper,14,-9,1525,30);
            prompt=Label(transform,"",21,lime,-470,205,940,45,new Vector2(.5f,0)); prompt.alignment=TextAnchor.MiddleCenter;
            notice=Label(transform,"",18,paper,-500,255,1000,56,new Vector2(.5f,0)); notice.alignment=TextAnchor.MiddleCenter;
            var search=Panel("Registro",transform,new Vector2(.5f,0),new Vector2(-150,170),new Vector2(300,7));
            search.GetComponent<Image>().color=new Color(0,0,0,.3f);
            searchFill=Panel("Progreso",search,new Vector2(0,1),Vector2.zero,new Vector2(0,7)).GetComponent<Image>(); searchFill.color=lime;
            damage=Panel("Daño",transform,new Vector2(0,1),Vector2.zero,new Vector2(1600,900)).GetComponent<Image>();
            damage.color=Color.clear; damage.raycastTarget=false;
            var damageRect=(RectTransform)damage.transform; damageRect.anchorMin=Vector2.zero; damageRect.anchorMax=Vector2.one; damageRect.offsetMin=damageRect.offsetMax=Vector2.zero;

            inventory=Panel("Mochila",transform,new Vector2(.5f,.5f),new Vector2(-340,290),new Vector2(680,580)).gameObject;
            Label(inventory.transform,"MOCHILA   /   SUMINISTROS",26,lime,28,-24,624,40);
            inventoryList=Label(inventory.transform,"",21,paper,28,-95,624,360); inventoryList.lineSpacing=1.6f;
            storage=Label(inventory.transform,"",17,paper,28,-438,624,88);
            Label(inventory.transform,"I o ESC para cerrar",16,lime,28,-538,624,30);

            menu=Panel("Menú",transform,new Vector2(.5f,.5f),new Vector2(-410,380),new Vector2(820,760)).gameObject;
            Label(menu.transform,"BOSQUE DE SANTA LUCÍA   /   SUPERVIVENCIA",16,lime,36,-28,748,30);
            menuTitle=Label(menu.transform,"FINAL DAY",52,paper,36,-76,748,78);
            menuBody=Label(menu.transform,"",20,paper,36,-166,748,210);
            stats=Label(menu.transform,"",17,lime,36,-374,748,50);
            startButton=Button(menu.transform,"COMENZAR EXPEDICIÓN   [ ENTER ]",new Vector2(36,-436),session.Begin);
            resumeButton=Button(menu.transform,"REANUDAR   [ ENTER / ESC ]",new Vector2(36,-436),session.Resume);
            restartButton=Button(menu.transform,"VOLVER A JUGAR   [ ENTER ]",new Vector2(36,-436),session.Restart);
            AudioSlider("MÚSICA", -524, GameAudio.Instance.MusicVolume, GameAudio.Instance.SetMusicVolume);
            AudioSlider("EFECTOS", -570, GameAudio.Instance.EffectsVolume, GameAudio.Instance.SetEffectsVolume);
            Button(menu.transform,"SALIR DEL JUEGO",new Vector2(526,-632),session.Quit,258);
            Label(menu.transform,"1 primera · 2 tercera · 3 táctica\nEl progreso se guarda al extraer.",17,paper,36,-636,475,65);
            Label(menu.transform,"VERSIÓN "+Application.version+"   /   WINDOWS   /   UN JUGADOR",15,lime,36,-716,748,26);
            inventory.SetActive(false);
        }

        void Update()
        {
            if(session==null||objective==null) return;
            objective.text=session.Objective;
            timer.text=$"{(int)session.Elapsed/60:00}:{(int)session.Elapsed%60:00}   /   INFECTADOS ABATIDOS {session.Kills}";
            mode.text=session.view.ModeLabel+"\nLINTERNA "+(session.view.TorchOn?"ON":"OFF")+"   ·   MOCHILA "+session.backpack.Stacks.Count+"/8";
            var ratio=session.health.Current/session.health.Maximum;
            healthText.text=$"SALUD   {Mathf.CeilToInt(session.health.Current)} / 100";
            healthFill.rectTransform.sizeDelta=new Vector2(238*ratio,12);
            healthFill.color=ratio<.3f?new Color(.9f,.3f,.2f):lime;
            ammo.text=session.combat.Melee?"MACHETE\nCUERPO A CUERPO":session.combat.Reloading?"RECARGANDO…":$"PISTOLA 9 mm\n{session.combat.Magazine:00}  /  {session.combat.Reserve:00}";
            prompt.text=string.IsNullOrEmpty(session.Prompt)?"":session.Prompt.Contains("mantener")?session.Prompt:"[ E ]  "+session.Prompt;
            notice.text=session.Notice;
            searchFill.rectTransform.sizeDelta=new Vector2(300*Mathf.Clamp01(session.SearchProgress),7);
            target.text=string.IsNullOrEmpty(session.combat.TargetLabel)?"":session.combat.TargetLabel+"\n"+Mathf.CeilToInt(session.combat.TargetHealth*100)+"%";
            crosshair.text=Time.time<session.combat.HitMarkerUntil?"×":"+";
            crosshair.color=Time.time<session.combat.HitMarkerUntil?orange:paper;
            crosshair.gameObject.SetActive(session.IsRunning && session.view.Mode!=ViewMode.Tactical);
            damage.color=new Color(.7f,.06f,.025f,session.Started?Mathf.Clamp01(1-(Time.unscaledTime-session.health.LastHitUnscaledTime)/.45f)*.28f:0);
            inventory.SetActive(session.InventoryOpen);
            storage.text=session.progress!=null?$"ALMACÉN · piezas {session.progress.Data.scrap} · vendas {session.progress.Data.bandages} · botiquines {session.progress.Data.medkits}\nBanco del refugio: 2 piezas + 2 vendas = 1 botiquín.\nH utiliza un botiquín al volver al juego.":"H utiliza un botiquín al volver al juego.";
            if(session.InventoryOpen)
            {
                var list=new StringBuilder();
                for(var i=0;i<session.backpack.Capacity;i++)
                {
                    if(i>=session.backpack.Stacks.Count) { list.AppendLine($"{i+1:00}   —"); continue; }
                    var item=session.backpack.Stacks[i];
                    var rarity=item.rarity==ItemRarity.Rare?"<color=#E8B363>RARO</color>":item.rarity==ItemRarity.Uncommon?"<color=#B9D77D>POCO COMÚN</color>":"COMÚN";
                    list.AppendLine($"{i+1:00}   {item.label} ×{item.count}   ·   {rarity}");
                }
                inventoryList.text=list.ToString();
            }
            var showMenu=!session.Started||session.Paused||session.Ended;
            menu.SetActive(showMenu);
            if(!showMenu)return;
            startButton.SetActive(!session.Started);
            resumeButton.SetActive(session.Started&&session.Paused&&!session.Ended);
            restartButton.SetActive(session.Ended);
            menuTitle.text=!session.Started?"FINAL DAY":session.Won?"REGRESASTE CON VIDA":session.health.IsDead?"NO SOBREVIVISTE":"PAUSA";
            menuBody.text=!session.Started
                ?"Un pueblo vacío. Una radio que todavía puede funcionar.\n\nEntra en la casa, recupera 4 piezas, 2 vendas y la radio. Vuelve al círculo verde del refugio.\n\nLas puertas requieren acceso. Disparar o romper ventanas atrae a los infectados."
                :session.Ended?session.Won?"La radio y los suministros están a salvo.\n\nCompletaste la expedición. Puedes repetirla y probar otra ruta, otra cámara o el machete."
                    :"Los suministros siguen ahí fuera.\n\nPrueba a mantener distancia, usar H para curarte y buscar cobertura. Los botiquines se encuentran en el refugio, la casa y el campamento."
                    :"La partida está detenida.\n\nE registra y recoge; mantén E al buscar en cajas.\nQ cambia entre pistola y machete. R recarga.\nH usa un botiquín. F enciende la linterna.";
            if(session.Won && !string.IsNullOrEmpty(session.ProgressNotice)) menuBody.text+="\n\n"+session.ProgressNotice;
            if(!session.Started && session.progress!=null && !string.IsNullOrEmpty(session.progress.LoadNotice)) menuBody.text+="\n"+session.progress.LoadNotice;
            stats.fontSize=session.progress!=null?16:18;
            stats.text=session.progress!=null?session.progress.Summary
                :$"TIEMPO  {(int)session.Elapsed/60:00}:{(int)session.Elapsed%60:00}     INFECTADOS ABATIDOS  {session.Kills}";
        }

        RectTransform Panel(string name,Transform parent,Vector2 anchor,Vector2 position,Vector2 size)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)); go.transform.SetParent(parent,false);
            var rect=(RectTransform)go.transform; rect.anchorMin=rect.anchorMax=anchor; rect.pivot=new Vector2(0,1); rect.anchoredPosition=position; rect.sizeDelta=size;
            var image=go.GetComponent<Image>(); image.color=new Color(.045f,.075f,.065f,.96f); image.raycastTarget=false;
            return rect;
        }
        Text Label(Transform parent,string value,int size,Color color,float x,float y,float width,float height,Vector2? anchor=null)
        {
            var go=new GameObject("Texto",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)); go.transform.SetParent(parent,false);
            var rect=(RectTransform)go.transform; rect.anchorMin=rect.anchorMax=anchor??new Vector2(0,1); rect.pivot=new Vector2(0,1);
            rect.anchoredPosition=new Vector2(x,y); rect.sizeDelta=new Vector2(width,height);
            var text=go.GetComponent<Text>(); text.font=font; text.fontSize=size; text.color=color; text.text=value; text.raycastTarget=false;
            return text;
        }
        void AudioSlider(string title,float y,float value,UnityEngine.Events.UnityAction<float> changed)
        {
            var caption=Label(menu.transform,title+"  "+Mathf.RoundToInt(value*100)+"%",17,paper,36,y,210,30);
            var rail=Panel(title,menu.transform,new Vector2(0,1),new Vector2(250,y-3),new Vector2(534,28));
            rail.GetComponent<Image>().color=new Color(.14f,.20f,.16f);
            var handle=Panel("Control",rail,new Vector2(0,1),Vector2.zero,new Vector2(18,28));
            handle.GetComponent<Image>().color=lime;
            var slider=rail.gameObject.AddComponent<Slider>();
            slider.targetGraphic=handle.GetComponent<Image>();
            slider.handleRect=handle;
            slider.direction=Slider.Direction.LeftToRight;
            slider.minValue=0; slider.maxValue=1;
            rail.GetComponent<Image>().raycastTarget=true;
            handle.GetComponent<Image>().raycastTarget=true;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(v=>{ caption.text=title+"  "+Mathf.RoundToInt(v*100)+"%"; changed(v); });
        }

        GameObject Button(Transform parent,string text,Vector2 position,UnityEngine.Events.UnityAction action,float width=748)
        {
            var rect=Panel("Botón",parent,new Vector2(0,1),position,new Vector2(width,64));
            var image=rect.GetComponent<Image>(); image.color=new Color(.35f,.43f,.24f); image.raycastTarget=true;
            var button=rect.gameObject.AddComponent<Button>(); button.targetGraphic=image; button.onClick.AddListener(action);
            var label=Label(rect,text,21,paper,16,-13,width-32,40); label.alignment=TextAnchor.MiddleCenter;
            return rect.gameObject;
        }
    }
}
