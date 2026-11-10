using System;
using System.IO;
using UnityEngine;

namespace FinalDay
{
    [Serializable]
    public sealed class RefugeData
    {
        public int version=1;
        public int expeditions, scrap, bandages, medkits, radios, kills;
        public float bestSeconds;
        public string lastExtraction="";
        public RefugeData Copy() => (RefugeData)MemberwiseClone();
        public bool Valid => version==1 && expeditions>=0 && scrap>=0 && bandages>=0
            && medkits>=0 && radios>=0 && kills>=0 && bestSeconds>=0
            && !float.IsNaN(bestSeconds) && !float.IsInfinity(bestSeconds);
    }

    // Every save is written in the same directory and atomically replaces the old file.
    // A failed write leaves the caller's inventory and in-memory balance unchanged.
    public sealed class RefugeStore
    {
        [Serializable] sealed class VersionHeader { public int version=0; }
        public string Path { get; }
        public RefugeStore(string path) { Path=System.IO.Path.GetFullPath(path); }

        public bool TryLoad(out RefugeData data,out string notice)
        {
            data=new RefugeData(); notice="";
            try
            {
                if(!File.Exists(Path)) return true;
                if(Read(Path,out data)) return true;
                if(Read(Path+".bak",out data)) { notice="Se recuperó la copia de seguridad del refugio."; return true; }
            }
            catch(Exception ex) when(ex is IOException||ex is UnauthorizedAccessException||ex is ArgumentException)
            { Debug.LogWarning("Final Day save read: "+ex.Message); }
            data=new RefugeData(); notice="No se pudo leer el refugio. El archivo se conserva sin cambios."; return false;
        }

        static bool Read(string path,out RefugeData data)
        {
            data=null;
            if(!File.Exists(path)) return false;
            try
            {
                var json=File.ReadAllText(path);
                var header=JsonUtility.FromJson<VersionHeader>(json);
                if(header==null||header.version!=1) return false;
                data=JsonUtility.FromJson<RefugeData>(json); return data!=null&&data.Valid;
            }
            catch(ArgumentException) { return false; }
        }

        public bool TrySave(RefugeData data,out string notice)
        {
            notice="";
            if(data==null||!data.Valid) { notice="Los datos del refugio no son válidos."; return false; }
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                using(var stream=new FileStream(Path+".tmp",FileMode.Create,FileAccess.Write,FileShare.None))
                using(var writer=new StreamWriter(stream))
                { writer.Write(JsonUtility.ToJson(data,true)); writer.Flush(); stream.Flush(true); }
                if(File.Exists(Path)) File.Replace(Path+".tmp",Path,Path+".bak",true);
                else File.Move(Path+".tmp",Path);
                return true;
            }
            catch(Exception ex) when(ex is IOException||ex is UnauthorizedAccessException||ex is ArgumentException)
            {
                Debug.LogWarning("Final Day save write: "+ex.Message);
                notice="No se pudo guardar. Los suministros no se descontaron.";
                return false;
            }
        }
    }

    public sealed class RefugeProgress : MonoBehaviour
    {
        public RefugeData Data { get; private set; } = new RefugeData();
        public string LoadNotice { get; private set; }
        public bool CanWrite { get; set; } = true;
        bool readable;
        RefugeStore store;
        public string Summary => $"REFUGIO · SALIDAS {Data.expeditions} · PIEZAS {Data.scrap} · VENDAS {Data.bandages}\nBOTIQUINES {Data.medkits} · RADIOS {Data.radios} · ABATIDOS {Data.kills}";

        void Awake()
        {
            Initialize(new RefugeStore(System.IO.Path.Combine(Application.persistentDataPath,"Refuge","profile-v1.json")));
        }

        public void Initialize(RefugeStore source)
        {
            store=source??throw new ArgumentNullException(nameof(source));
            readable=store.TryLoad(out var data,out var notice); Data=data; LoadNotice=notice;
        }

        bool Commit(RefugeData next,out string notice)
        {
            if(!CanWrite) { notice="Sesión de prueba: progreso sin guardar."; return false; }
            if(!readable) { notice=LoadNotice; return false; }
            if(!store.TrySave(next,out notice)) return false;
            Data=next; return true;
        }

        public bool RecordExtraction(string id,Backpack bag,int kills,float seconds,out string notice)
        {
            notice="";
            if(string.IsNullOrEmpty(id)||bag==null||kills<0||seconds<0||float.IsNaN(seconds)||float.IsInfinity(seconds)) return false;
            if(Data.lastExtraction==id) { notice="Esta expedición ya está guardada."; return true; }
            var next=Data.Copy();
            try
            {
                checked {
                    next.expeditions++; next.scrap+=bag.Count("scrap"); next.bandages+=bag.Count("bandage");
                    next.medkits+=bag.Count("medkit"); next.radios+=bag.Count("radio"); next.kills+=kills;
                }
            }
            catch(OverflowException) { notice="El almacén alcanzó su límite."; return false; }
            next.lastExtraction=id;
            if(next.expeditions==1||seconds<next.bestSeconds) next.bestSeconds=seconds;
            if(!Commit(next,out notice)) return false;
            notice="Suministros guardados en el refugio. Puedes iniciar otra expedición."; return true;
        }

        public string CraftMedkit()
        {
            if(Data.scrap<2||Data.bandages<2) return "El almacén necesita 2 piezas y 2 vendas. Regresa con suministros.";
            if(Data.medkits==int.MaxValue) return "El almacén de botiquines está lleno.";
            var next=Data.Copy(); next.scrap-=2; next.bandages-=2; next.medkits++;
            return Commit(next,out var notice)?"Botiquín fabricado. Recógelo en el almacén del refugio.":notice;
        }

        public string TakeMedkit(Backpack bag)
        {
            if(Data.medkits<=0) return "No hay botiquines guardados. Fabrica uno en el banco de trabajo.";
            if(!bag.TryAdd("medkit","Botiquín",1,10,ItemRarity.Uncommon)) return "La mochila no tiene espacio.";
            var next=Data.Copy(); next.medkits--;
            if(Commit(next,out var notice)) return "Botiquín retirado del almacén. H para usarlo.";
            bag.TryRemove("medkit",1);
            return notice;
        }
    }

    public sealed class RefugeStation : WorldInteractable
    {
        public RefugeProgress progress;
        public bool workbench;
        public override string Prompt => workbench?"Fabricar botiquín · almacén: 2 piezas + 2 vendas"
            :"Almacén del refugio · retirar botiquín ("+progress.Data.medkits+")";
        public override string Use(Backpack backpack,Transform player) => workbench?progress.CraftMedkit():progress.TakeMedkit(backpack);
    }
}
