using UnityEngine;

namespace FinalDay
{
    // One scene-owned director; a bounded pool prevents a new object per shot.
    public sealed class GameAudio : MonoBehaviour
    {
        public static GameAudio Instance { get; private set; }
        const string MusicKey = "FinalDay.MusicVolume";
        const string EffectsKey = "FinalDay.EffectsVolume";
        static AudioClip soundtrack;
        readonly AudioSource[] effects = new AudioSource[12];
        readonly float[] gains = new float[12];
        AudioSource music;
        SurvivalSession session;
        int nextEffect;
        bool dirty;
        float saveAt;
        public float MusicVolume { get; private set; }
        public float EffectsVolume { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            MusicVolume = ValidVolume(PlayerPrefs.GetFloat(MusicKey, .35f));
            EffectsVolume = ValidVolume(PlayerPrefs.GetFloat(EffectsKey, .75f));
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.spatialBlend = 0;
            if (soundtrack == null)
            {
                var samples = OriginalSoundtrack.Compose();
                soundtrack = AudioClip.Create("Santa Lucía · ambiente original", samples.Length, 1, OriginalSoundtrack.SampleRate, false);
                soundtrack.SetData(samples, 0);
            }
            music.clip = soundtrack;
            music.volume = MusicVolume;
            music.Play();
            for (var i = 0; i < effects.Length; i++)
            {
                var source = new GameObject("SFX " + i).AddComponent<AudioSource>();
                source.transform.SetParent(transform, false);
                source.playOnAwake = false;
                source.spatialBlend = 1;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.minDistance = 2;
                source.maxDistance = 40;
                effects[i] = source;
            }
            session = GetComponent<SurvivalSession>();
            if (session != null) session.StateChanged += OnStateChanged;
        }

        public static float ValidVolume(float value) => float.IsNaN(value) || float.IsInfinity(value) ? 0 : Mathf.Clamp01(value);
        public void SetMusicVolume(float value)
        {
            MusicVolume = ValidVolume(value);
            music.volume = MusicVolume;
            PlayerPrefs.SetFloat(MusicKey, MusicVolume);
            ScheduleSave();
        }
        public void SetEffectsVolume(float value)
        {
            EffectsVolume = ValidVolume(value);
            for (var i = 0; i < effects.Length; i++) effects[i].volume = gains[i] * EffectsVolume;
            PlayerPrefs.SetFloat(EffectsKey, EffectsVolume);
            ScheduleSave();
        }
        void ScheduleSave() { dirty = true; saveAt = Time.unscaledTime + 1; }
        void Update() { if (dirty && Time.unscaledTime >= saveAt) SaveSettings(); }
        void SaveSettings() { if (!dirty) return; PlayerPrefs.Save(); dirty = false; }

        public void PlayEffect(AudioClip clip, Vector3 position, float gain)
        {
            var index = nextEffect++ % effects.Length;
            var source = effects[index];
            source.Stop();
            source.transform.position = position;
            gains[index] = ValidVolume(gain);
            source.volume = gains[index] * EffectsVolume;
            source.clip = clip;
            source.Play();
        }
        void OnStateChanged(ExpeditionState state)
        {
            foreach (var source in effects)
                if (state == ExpeditionState.Playing) source.UnPause(); else source.Pause();
        }
        void OnDestroy()
        {
            if (Instance != this) return;
            SaveSettings();
            if (session != null) session.StateChanged -= OnStateChanged;
            Instance = null;
        }
    }
}
