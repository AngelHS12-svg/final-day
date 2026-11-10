using UnityEngine;

namespace FinalDay
{
    public static class BlenderArt
    {
        public static GameObject Create(string asset, Transform parent, Vector3 position)
        {
            var prefab=Resources.Load<GameObject>("FinalDay/Models/"+asset);
            if(prefab==null) return null;
            var instance=Object.Instantiate(prefab,parent,false);
            instance.name=asset;
            instance.transform.localPosition=position;
            return instance;
        }
    }
}
