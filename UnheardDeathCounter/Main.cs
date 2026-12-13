
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(KillCount.KillCount), "Kill Count", "4.0.0", "Lunar")]

namespace KillCount
{
    public class KillCount : MelonMod
    {
        private GUIStyle style;
        private int lastDeadCount = -1;

        public override void OnApplicationStart()
        {
            MelonLogger.Msg("Kill count starting");
            MelonCoroutines.Start(Audio.LoadAll());
        }

        public override void OnGUI()
        {
            SuicideSystem deth = SuicideSystem.instance;
            if (deth == null) return;

            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label);
                style.fontSize = 20;
                style.alignment = TextAnchor.UpperCenter;
                style.normal.textColor = Color.white;
                style.fontStyle = FontStyle.Bold;
                style.richText = true;
            }

            string text =
                "People Killed: <color=#FF3333>" + deth.deadCount + "</color>" +
                " | Wounded: " + deth.woundedCount;

            GUI.Label(new Rect(0, 10, Screen.width, 35), text, style);
        }

        public override void OnUpdate()
        {
            SuicideSystem deth = SuicideSystem.instance;
            if (deth == null) return;

            if (deth.deadCount == lastDeadCount) return;

            lastDeadCount = deth.deadCount;

            if (deth.deadCount == 2)
            {
                Audio.Play("2kill.mp3");
            }
            else if (deth.deadCount == 3)
            {
                Audio.Play("tripl.mp3");
            }
            else if (deth.deadCount == 14)
            {
                Audio.Play("ultra.mp3");
            }
        }
    }
}
