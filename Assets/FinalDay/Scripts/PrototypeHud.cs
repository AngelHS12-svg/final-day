using UnityEngine;
using UnityEngine.UI;

namespace FinalDay
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        public ExplorationSession session;
        readonly Color ink = new Color(.87f, .91f, .87f);
        readonly Color accent = new Color(.76f, .91f, .35f);
        Text objective, mode, prompt, notice, slots, inventoryHint;
        GameObject inventoryPanel;
        Font font;

        void Start()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = .5f;

            var header = Panel("Header", transform, new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(24, -24), new Vector2(520, 155));
            Label(header, "FINAL DAY   /   PRUEBA DE EXPLORACIÓN", 21, accent, 18, -14, 485, 30);
            objective = Label(header, "", 19, ink, 18, -53, 480, 85);
            mode = Label(transform, "", 17, ink, -444, -28, 420, 80, new Vector2(1, 1));
            mode.alignment = TextAnchor.UpperRight;
            var crosshair = Label(transform, "+", 24, accent, -12, 12, 24, 30, new Vector2(.5f, .5f));
            crosshair.alignment = TextAnchor.MiddleCenter;

            var bottom = Panel("Controls", transform, new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(24, 110), new Vector2(1000, 86));
            Label(bottom, "WASD  Mover     SHIFT  Correr     F  Linterna     E  Interactuar", 18, ink, 18, -10, 970, 28);
            Label(bottom, "V / 1 · 2 · 3  Cámara     I  Mochila     ESC  Liberar ratón / volver", 17, accent, 18, -46, 970, 28);
            inventoryHint = Label(transform, "", 18, ink, -400, 80, 376, 50, new Vector2(1, 0));
            inventoryHint.alignment = TextAnchor.MiddleRight;
            prompt = Label(transform, "", 22, accent, -450, 160, 900, 45, new Vector2(.5f, 0));
            prompt.alignment = TextAnchor.MiddleCenter;
            notice = Label(transform, "", 19, ink, -500, 210, 1000, 60, new Vector2(.5f, 0));
            notice.alignment = TextAnchor.MiddleCenter;

            inventoryPanel = Panel("Backpack", transform, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
                new Vector2(-300, 270), new Vector2(600, 540)).gameObject;
            Label(inventoryPanel.transform, "MOCHILA   /   8 CASILLAS", 25, accent, 26, -22, 545, 40);
            slots = Label(inventoryPanel.transform, "", 21, ink, 26, -84, 545, 360);
            slots.lineSpacing = 1.6f;
            Label(inventoryPanel.transform, "I o ESC para volver · El progreso dura esta sesión", 16, ink, 26, -478, 550, 40);
            inventoryPanel.SetActive(false);
        }

        void Update()
        {
            if (objective == null || session == null) return;
            objective.text = session.Objective;
            mode.text = session.view.ModeLabel + "\nLINTERNA " + (session.view.TorchOn ? "ENCENDIDA" : "APAGADA");
            prompt.text = session.Paused ? "Controles suspendidos · ESC para volver"
                : string.IsNullOrEmpty(session.Prompt) ? "" : "[ E ]  " + session.Prompt;
            notice.text = session.Notice;
            inventoryHint.text = $"MOCHILA  {session.backpack.Stacks.Count} / {session.backpack.Capacity}    [ I ]";
            inventoryPanel.SetActive(session.InventoryOpen);
            if (!session.InventoryOpen) return;
            var lines = new System.Text.StringBuilder();
            for (var i = 0; i < session.backpack.Capacity; i++)
            {
                if (i < session.backpack.Stacks.Count)
                {
                    var stack = session.backpack.Stacks[i];
                    var rarity = stack.rarity == ItemRarity.Rare ? "Raro" : stack.rarity == ItemRarity.Uncommon ? "Poco común" : "Común";
                    lines.AppendLine($"{i + 1:00}   {stack.label} ×{stack.count}  ·  {rarity}");
                }
                else lines.AppendLine($"{i + 1:00}   —");
            }
            slots.text = lines.ToString();
        }

        RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(.025f, .045f, .045f, .93f);
            go.GetComponent<Image>().raycastTarget = false;
            return rect;
        }

        Text Label(Transform parent, string value, int size, Color color, float x, float y, float width, float height, Vector2? anchor = null)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = anchor ?? new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.text = value;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }
    }
}
