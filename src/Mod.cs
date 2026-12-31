using System;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(DescenderCool.CoolMod), "Descender Cool", "1.0.0", "snowtimmyyt-tech")]
[assembly: MelonGame(null, null)]

namespace DescenderCool
{
    public class CoolMod : MelonMod
    {
        private bool failed;

        public override void OnInitializeMelon()
        {
            Extras.Register();
            MenuFx.Level = Mathf.Clamp(PlayerPrefs.GetInt("dcool.fx", 2), 0, 2);
        }

        public override void OnUpdate()
        {
            try
            {
                if (Input.GetKeyDown(KeyCode.Insert) || Input.GetKeyDown(KeyCode.F7)) Menu.Toggle();
                if (Menu.Open && Input.GetKeyDown(KeyCode.Escape)) Menu.Toggle();
                Menu.Keys();
                Ride.Update();
                Effects.Update();
                Extras.Update();
                Fx.Update(Time.unscaledDeltaTime);
            }
            catch (Exception e) { Report(e); }
        }

        public override void OnFixedUpdate()
        {
            try { Ride.FixedUpdate(); Extras.FixedUpdate(); }
            catch (Exception e) { Report(e); }
        }

        public override void OnLateUpdate()
        {
            try
            {
                Effects.LateUpdate();
                Extras.LateUpdate();
                if (Menu.WantsMouse) { Cursor.visible = true; Cursor.lockState = CursorLockMode.None; }
            }
            catch (Exception e) { Report(e); }
        }

        public override void OnGUI()
        {
            try
            {
                Draw.Init();
                if (Event.current.type == EventType.Repaint)
                {
                    Effects.Overlay();
                    Fx.DrawWorld();
                    Extras.Gui();
                }
                Menu.Draw_();
            }
            catch (Exception e) { Report(e); }
        }

        private void Report(Exception e)
        {
            if (failed) return;   // log once, not every frame
            failed = true;
            MelonLogger.Msg("Descender Cool error: " + e);
        }
    }
}
